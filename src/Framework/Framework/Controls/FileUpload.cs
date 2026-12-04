using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using DotVVM.Framework.Binding;
using DotVVM.Framework.Binding.Expressions;
using DotVVM.Framework.Compilation.ControlTree;
using DotVVM.Framework.Compilation.ControlTree.Resolved;
using DotVVM.Framework.Compilation.Validation;
using DotVVM.Framework.Configuration;
using DotVVM.Framework.Hosting;
using DotVVM.Framework.ResourceManagement;
using DotVVM.Framework.Security;
using Microsoft.Extensions.DependencyInjection;

namespace DotVVM.Framework.Controls
{
    /// <summary>
    /// Renders a FileUpload control allowing users to upload one or multiple files asynchronously.
    /// </summary>
    [ControlMarkupOptions(AllowContent = false)]
    public class FileUpload : HtmlGenericControl
    {
        public FileUpload()
            : base("div", false)
        {
        }

        /// <summary>
        /// Gets or sets a collection of uploaded files.
        /// </summary>
        [MarkupOptions(AllowHardCodedValue = false, Required = true)]
        public UploadedFilesCollection? UploadedFiles
        {
            get { return (UploadedFilesCollection?)GetValue(UploadedFilesProperty); }
            set { SetValue(UploadedFilesProperty, value); }
        }

        public static readonly DotvvmProperty UploadedFilesProperty
            = DotvvmProperty.Register<UploadedFilesCollection?, FileUpload>(p => p.UploadedFiles);

        /// <summary>
        /// Gets or sets whether the user can select multiple files at once. It is enabled by default.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public bool AllowMultipleFiles
        {
            get { return (bool)GetValue(AllowMultipleFilesProperty)!; }
            set { SetValue(AllowMultipleFilesProperty, value); }
        }

        public static readonly DotvvmProperty AllowMultipleFilesProperty
            = DotvvmProperty.Register<bool, FileUpload>(p => p.AllowMultipleFiles, true);

        /// <summary>
        /// Gets or sets the types of files that the server accepts. It must be a comma-separated list of unique content type
        /// specifiers (e.g. ".jpg,image/png,audio/*"). All file types are allowed by default.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public string? AllowedFileTypes
        {
            get { return GetValue(AllowedFileTypesProperty) as string; }
            set { SetValue(AllowedFileTypesProperty, value); }
        }

        public static readonly DotvvmProperty AllowedFileTypesProperty
            = DotvvmProperty.Register<string?, FileUpload>(p => p.AllowedFileTypes);

        /// <summary>
        /// Gets or sets the <see href="https://developer.mozilla.org/en-US/docs/Web/HTML/Attributes/capture">&lt;input capture="..." attribute</see>.
        /// It specifies that, optionally, a new file should be captured, and which device should be used to capture that new media of a type defined by the <see cref="AllowedFileTypes" /> property.
        /// Allowed values are "user" and "environment" to select if front-facing or rear-facing camera/microphone should be used.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public string? Capture
        {
            get { return GetValue(CaptureProperty) as string; }
            set { SetValue(CaptureProperty, value); }
        }

        public static readonly DotvvmProperty CaptureProperty
            = DotvvmProperty.Register<string?, FileUpload>(p => p.Capture);

        /// <summary>
        /// Gets or sets the maximum size of files in megabytes (MB). The size is not limited by default.
        /// When file exceeding the limit is uploaded, the <see cref="UploadedFilesCollection.Error" /> property is set to "Uploaded file is too large."
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public int? MaxFileSize
        {
            get { return GetValue(MaxFileSizeProperty) as int?; }
            set { SetValue(MaxFileSizeProperty, value); }
        }

        public static readonly DotvvmProperty MaxFileSizeProperty
            = DotvvmProperty.Register<int?, FileUpload>(c => c.MaxFileSize);

        /// <summary>
        /// Gets or sets the text on the upload button. The default value is "Upload".
        /// </summary>
        public string UploadButtonText
        {
            get { return (string)GetValue(UploadButtonTextProperty)!; }
            set { SetValue(UploadButtonTextProperty, value ?? throw new ArgumentNullException(nameof(value))); }
        }

        public static readonly DotvvmProperty UploadButtonTextProperty
            = DotvvmProperty.Register<string, FileUpload>(c => c.UploadButtonText, Resources.Controls.FileUpload_UploadButtonText, true);

        /// <summary>
        /// Gets or sets the text on the indicator showing number of files. The default value is "{0} files". The number of files
        /// will be substituted for the "{0}" placeholder.
        /// </summary>
        public string? NumberOfFilesIndicatorText
        {
            get { return (string?)GetValue(NumberOfFilesIndicatorTextProperty); }
            set { SetValue(NumberOfFilesIndicatorTextProperty, value); }
        }

        public static readonly DotvvmProperty NumberOfFilesIndicatorTextProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.NumberOfFilesIndicatorText, Resources.Controls.FileUpload_NumberOfFilesText, true);

        /// <summary>
        /// Gets or sets the HTML shown in place of <see cref="NumberOfFilesIndicatorText"/>. The "{0}" placeholder is replaced with the file count.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public string? NumberOfFilesIndicatorHtml
        {
            get { return (string?)GetValue(NumberOfFilesIndicatorHtmlProperty); }
            set { SetValue(NumberOfFilesIndicatorHtmlProperty, value); }
        }

        public static readonly DotvvmProperty NumberOfFilesIndicatorHtmlProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.NumberOfFilesIndicatorHtml, null, true);

        /// <summary>
        /// Gets or sets the text that appears when there is an error during the upload.
        /// </summary>
        public string? UploadErrorMessageText
        {
            get { return (string?)GetValue(UploadErrorMessageTextProperty); }
            set { SetValue(UploadErrorMessageTextProperty, value); }
        }

        public static readonly DotvvmProperty UploadErrorMessageTextProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.UploadErrorMessageText, null, true);

        /// <summary>
        /// Gets or sets the HTML shown in place of <see cref="UploadErrorMessageText"/> when an upload fails.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public string? UploadErrorMessageHtml
        {
            get { return (string?)GetValue(UploadErrorMessageHtmlProperty); }
            set { SetValue(UploadErrorMessageHtmlProperty, value); }
        }

        public static readonly DotvvmProperty UploadErrorMessageHtmlProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.UploadErrorMessageHtml, null, true);

        /// <summary>
        /// Gets or sets the text that appears when all files are uploaded successfully.
        /// </summary>
        public string? SuccessMessageText
        {
            get { return (string?)GetValue(SuccessMessageTextProperty); }
            set { SetValue(SuccessMessageTextProperty, value); }
        }

        public static readonly DotvvmProperty SuccessMessageTextProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.SuccessMessageText, null, true);

        /// <summary>
        /// Gets or sets the HTML shown in place of <see cref="SuccessMessageText"/> when all files are uploaded successfully.
        /// </summary>
        [MarkupOptions(AllowBinding = false)]
        public string? SuccessMessageHtml
        {
            get { return (string?)GetValue(SuccessMessageHtmlProperty); }
            set { SetValue(SuccessMessageHtmlProperty, value); }
        }

        public static readonly DotvvmProperty SuccessMessageHtmlProperty
            = DotvvmProperty.Register<string?, FileUpload>(c => c.SuccessMessageHtml, null, true);

        /// <summary>
        /// Gets or sets a command that is triggered when the upload is complete.
        /// </summary>
        [MarkupOptions(AllowHardCodedValue = false)]
        public Command? UploadCompleted
        {
            get { return (Command?)GetValue(UploadCompletedProperty); }
            set { SetValue(UploadCompletedProperty, value); }
        }

        public static readonly DotvvmProperty UploadCompletedProperty
            = DotvvmProperty.Register<Command?, FileUpload>(p => p.UploadCompleted);

        protected internal override void OnPreRender(IDotvvmRequestContext context)
        {
            if (!IsPropertySet(UploadedFilesProperty))
            {
                throw new DotvvmControlException(this, "The UploadedFiles property of the FileUpload cannot be null!");
            }
            context.ResourceManager.AddRequiredResource(ResourceConstants.DotvvmFileUploadCssResourceName);
            base.OnPreRender(context);
        }

        protected override void AddAttributesToRender(IHtmlWriter writer, IDotvvmRequestContext context)
        {
            var uploadedFiles = GetValueBinding(UploadedFilesProperty);
            if (uploadedFiles is null)
            {
                throw new DotvvmControlException(this, "The UploadedFiles property of the FileUpload control must be bound using a value binding!");
            }
            writer.AddKnockoutDataBind("with", uploadedFiles, this);
            writer.AddAttribute("class", "dotvvm-upload", true);

            var uploadCompletedBinding = GetCommandBinding(UploadCompletedProperty);
            if (uploadCompletedBinding != null)
            {
                writer.AddAttribute("data-dotvvm-upload-completed", KnockoutHelper.GenerateClientPostBackScript(nameof(UploadCompleted), uploadCompletedBinding, this, useWindowSetTimeout: true, returnValue: null));
            }

            base.AddAttributesToRender(writer, context);
        }

        protected override void RenderContents(IHtmlWriter writer, IDotvvmRequestContext context)
        {
            RenderUploadButton(writer);
            RenderInputControl(writer, context);
            RenderUploadedFilesTitle(writer);
            RenderProgressWrapper(writer);
            RenderResultTitle(writer);

            base.RenderContents(writer, context);
        }

        private void RenderResultTitle(IHtmlWriter writer)
        {
            // render result
            writer.AddAttribute("class", "dotvvm-upload-result");
            if (IsPropertySet(UploadErrorMessageHtmlProperty) || IsPropertySet(SuccessMessageHtmlProperty))
            {
                var error = UploadErrorMessageHtml;
                var success = SuccessMessageHtml;
                if (error is null || success is null)
                    throw new DotvvmControlException(this, "SuccessMessageHtml and UploadErrorMessageHtml must both be set.");
                writer.AddKnockoutDataBind("html", $"Error() ? {KnockoutHelper.MakeStringLiteral(error)} : {KnockoutHelper.MakeStringLiteral(success)}");
            }
            else
            {
                var error = UploadErrorMessageText ?? Resources.Controls.FileUpload_UploadErrorMessageText;
                var success = SuccessMessageText ?? Resources.Controls.FileUpload_SuccessMessageText;
                writer.AddKnockoutDataBind("text", $"Error() ? {KnockoutHelper.MakeStringLiteral(error)} : {KnockoutHelper.MakeStringLiteral(success)}");
            }
            writer.AddKnockoutDataBind("attr", "{ title: Error }");
            writer.AddKnockoutDataBind("css", "{ 'dotvvm-upload-result-success': !Error(), 'dotvvm-upload-result-error': Error }");
            writer.AddKnockoutDataBind("visible", "!IsBusy() && Files().length > 0");
            writer.RenderBeginTag("span");
            writer.RenderEndTag();
        }

        private static void RenderProgressWrapper(IHtmlWriter writer)
        {
            // render progress wrapper
            writer.AddKnockoutDataBind("visible", "IsBusy");
            writer.AddAttribute("class", "dotvvm-upload-progress-wrapper");
            writer.RenderBeginTag("span");
            writer.AddAttribute("class", "dotvvm-upload-progress");
            writer.AddKnockoutDataBind("style", "{ 'width': (Progress() == -1 ? '50' : Progress()) + '%' }");
            writer.RenderBeginTag("span");
            writer.RenderEndTag();
            writer.RenderEndTag();
        }

        private void RenderUploadedFilesTitle(IHtmlWriter writer)
        {
            // render upload files
            writer.AddAttribute("class", "dotvvm-upload-files");
            if (IsPropertySet(NumberOfFilesIndicatorHtmlProperty))
            {
                writer.AddKnockoutDataBind("html", $"dotvvm.globalize.format({KnockoutHelper.MakeStringLiteral(NumberOfFilesIndicatorHtml ?? "")}, Files().length)");

            }
            else
            {
                writer.AddKnockoutDataBind("text", $"dotvvm.globalize.format({KnockoutHelper.MakeStringLiteral(NumberOfFilesIndicatorText ?? "")}, Files().length)");
            }
            writer.RenderBeginTag("span");
            writer.RenderEndTag();
        }

        private void RenderUploadButton(IHtmlWriter writer)
        {
            // render upload button
            writer.AddAttribute("class", "dotvvm-upload-button");
            writer.AddKnockoutDataBind("visible", "!IsBusy()");
            writer.RenderBeginTag("span");
            writer.AddAttribute("href", "javascript:;");
            writer.AddAttribute("onclick", "dotvvm.fileUpload.showUploadDialog(this); return false;");
            writer.RenderBeginTag("a");
            writer.WriteText(UploadButtonText);
            writer.RenderEndTag();
            writer.RenderEndTag();
        }

        private void RenderInputControl(IHtmlWriter writer, IDotvvmRequestContext context)
        {
            writer.AddStyleAttribute("display", "none");
            writer.AddAttribute("type", "file");

            if (AllowMultipleFiles)
            {
                writer.AddAttribute("multiple", "multiple");
            }

            if (!string.IsNullOrWhiteSpace(AllowedFileTypes))
            {
                writer.AddAttribute("accept", AllowedFileTypes);
            }
            if (!string.IsNullOrWhiteSpace(Capture))
            {
                writer.AddAttribute("capture", Capture);
            }

            var url = context.TranslateVirtualPath(GetFileUploadHandlerUrl());

            var tokenData = new FileUploadToken {
                AllowedFileTypes = AllowedFileTypes,
                MaxFileSize = (long?)MaxFileSize * 1024 * 1024
            };
            var tokenJson = JsonSerializer.SerializeToUtf8Bytes(tokenData, DefaultSerializerSettingsProvider.Instance.SettingsHtmlUnsafe);
            var protector = context.Services.GetRequiredService<IViewModelProtector>();
            var token = Convert.ToBase64String(protector.Protect(tokenJson, "FileUpload", ProtectionHelpers.GetUserIdentity(context)));

            writer.AddKnockoutDataBind("dotvvm-FileUpload", JsonSerializer.Serialize(new { url = url, token = token }, DefaultSerializerSettingsProvider.Instance.SettingsHtmlUnsafe));
            writer.RenderSelfClosingTag("input");

        }

        private string GetFileUploadHandlerUrl()
        {
            return "~/" + HostingConstants.FileUploadHandlerMatchUrl;
        }

        [ControlUsageValidator]
        public static IEnumerable<ControlUsageError> ValidateUsage(ResolvedControl control)
        {
            if (control.HasProperty(SuccessMessageHtmlProperty) != control.HasProperty(UploadErrorMessageHtmlProperty))
            {
                yield return new ControlUsageError(
                    $"SuccessMessageHtml and UploadErrorMessageHtml must both be set.",
                    control.GetProperty(UploadErrorMessageHtmlProperty)?.DothtmlNode,
                    control.GetProperty(SuccessMessageHtmlProperty)?.DothtmlNode);
            }

            foreach (var (prop1, prop2) in new [] {
                (SuccessMessageHtmlProperty, SuccessMessageTextProperty),
                (UploadErrorMessageHtmlProperty, UploadErrorMessageTextProperty),
                (NumberOfFilesIndicatorHtmlProperty, NumberOfFilesIndicatorTextProperty)
            })
            {
                if (control.HasProperty(prop1) && control.HasProperty(prop2))
                {
                    yield return new ControlUsageError(
                        $"{prop1.Name} and {prop2.Name} cannot be set at the same time.",
                        control.GetProperty(prop1)?.DothtmlNode,
                        control.GetProperty(prop2)?.DothtmlNode
                    );
                }
            }
        }
    }
}
