using System;
using System.Threading.Tasks;
using DotVVM.Framework.Hosting;
using DotVVM.Framework.Runtime.Filters;

namespace DotVVM.HotReload
{
    /// <summary>Loads the Hot Reload client on pages where it is enabled.</summary>
    public sealed class HotReloadPageFilter : IPageActionFilter
    {
        internal static bool IsEnabled(IDotvvmRequestContext context) =>
            context.Configuration.Debug && context.Configuration.Runtime.HotReload.IsEnabledForRoute(context.Route?.RouteName);

        public Task OnPageInitializedAsync(IDotvvmRequestContext context)
        {
            if (IsEnabled(context))
                context.ResourceManager.AddRequiredResource("dotvvm-hotreload");

            return Task.CompletedTask;
        }

        public Task OnPageRenderedAsync(IDotvvmRequestContext context) => Task.CompletedTask;

        public Task OnPageExceptionAsync(IDotvvmRequestContext context, Exception exception) => Task.CompletedTask;
    }
}
