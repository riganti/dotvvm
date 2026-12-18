using System;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using DotVVM.Framework.Compilation;
using DotVVM.Framework.ViewModel;

namespace DotVVM.Framework.Diagnostics
{
    public class CompilationPageViewModel : DotvvmViewModelBase
    {
        private static readonly SemaphoreSlim compilationSemaphore = new(1, 1);
        private static int forceRecompileAttempts;

        private readonly IDotvvmViewCompilationService viewCompilationService;

        public ImmutableArray<DotHtmlFileInfo> Routes => viewCompilationService.GetRoutes();
        public ImmutableArray<DotHtmlFileInfo> MasterPages => viewCompilationService.GetMasterPages();
        public ImmutableArray<DotHtmlFileInfo> Controls => viewCompilationService.GetControls();

        [Bind(Direction.ServerToClientFirstRequest)] // allow client modification while command is running
        public int ActiveTab { get; set; } = 0;

        [Bind(Direction.ServerToClient)]
        public string CompilationMessage { get; private set; } = "";

        public string PathBase => Context.TranslateVirtualPath("~/");

        public bool ShowInlineDiagnostics { get; set; } = true;
        public int DefaultShownDiagnosticLimit { get; set; } = 8;

        public CompilationPageViewModel(IDotvvmViewCompilationService viewCompilationService)
        {
            this.viewCompilationService = viewCompilationService;
        }

        public override async Task Init()
        {
            var isAuthorized = await Context.Configuration.Diagnostics.CompilationPage.AuthorizationPredicate(Context);
            if (!isAuthorized)
            {
                await Context.RejectRequest("Unauthorized access to compilation page");
                return;
            }

            await base.Init();
        }

        public async Task CompileAll(bool forceRecompile)
        {
            CompilationMessage = "";
            if (!compilationSemaphore.Wait(0))
            {
                CompilationMessage = "A compilation is already running.";
                return;
            }
            try
            {
                var isDebug = Context.Configuration.Debug;
                if (forceRecompile && !isDebug)
                {
                    var limit = Context.Configuration.Runtime.MaxDiagnosticRecompileAttempts;
                    if (forceRecompileAttempts >= limit)
                    {
                        CompilationMessage = $"The limit of {limit} forced recompile attempts has been reached. The count resets when the process restarts. The limit can be increased in MaxDiagnosticRecompileAttempts.";
                        return;
                    }

                    forceRecompileAttempts++;
                }

                // restrict to single threaded build in production to avoid spiking CPU usage
                await viewCompilationService.CompileAll(buildInParallel: isDebug, forceRecompile: forceRecompile);
            }
            finally
            {
                compilationSemaphore.Release();
            }
        }

        public void BuildView(DotHtmlFileInfo file)
        {
            viewCompilationService.BuildView(file, out _);
        }
    }
}
