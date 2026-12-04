using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using Newtonsoft.Json.Linq;
using DotVVM.Framework.Configuration;
using DotVVM.Framework.Controls;
using DotVVM.Framework.Routing;
using DotVVM.Framework.ResourceManagement;
using DotVVM.Framework.Runtime;
using DotVVM.Framework.Storage;
using System.Diagnostics;
using DotVVM.Framework.Controls.Infrastructure;
using DotVVM.Framework.Hosting.Middlewares;
using DotVVM.Framework.ViewModel;
using DotVVM.Framework.ViewModel.Serialization;
using Microsoft.Extensions.DependencyInjection;
using DotVVM.Framework.Runtime.Tracing;
using DotVVM.Framework.Utils;
using DotVVM.Framework.Compilation.Javascript;

namespace DotVVM.Framework.Hosting
{
    public interface IHttpRedirectService
    {
        void WriteRedirectResponse(IHttpContext httpContext, string url, int statusCode = (int)HttpStatusCode.Redirect, bool replaceInHistory = false, bool allowSpaRedirect = false, string? downloadName = null);
    }

    public class DefaultHttpRedirectService: IHttpRedirectService
    {
        private readonly DotvvmSecurityConfiguration security;

        [Obsolete("Please provide the DotvvmSecurityConfiguration argument")]
        public DefaultHttpRedirectService() : this(new DotvvmSecurityConfiguration())
        {
        }

        public DefaultHttpRedirectService(DotvvmSecurityConfiguration security)
        {
            this.security = security;
        }

        public void WriteRedirectResponse(IHttpContext httpContext, string url, int statusCode = (int)HttpStatusCode.Redirect, bool replaceInHistory = false, bool allowSpaRedirect = false, string? downloadName = null)
        {
            ValidateRedirectScheme(httpContext.Request, url);

            if (DotvvmRequestContext.DetermineRequestType(httpContext) is DotvvmRequestType.Navigate)
            {
                httpContext.Response.Headers["Location"] = url;
                httpContext.Response.StatusCode = statusCode;
            }
            else
            {
                httpContext.Response.StatusCode = 200;
                httpContext.Response.ContentType = "application/json";
                httpContext.Response
                    .WriteAsync(DefaultViewModelSerializer.GenerateRedirectActionResponse(url, replaceInHistory, allowSpaRedirect, downloadName))
                    .GetAwaiter().GetResult();
               //   ^ we just wait for this Task. Redirect API never was async and the response size is small enough that we can't quite safely wait for the result
               //     .GetAwaiter().GetResult() preserves stack traces across async calls, thus I like it more that .Wait()
            }
        }

        private void ValidateRedirectScheme(IHttpRequest request, string url)
        {
            // You'd think we can use the .NET Uri parser, but nope, there are parser differentials with browsers (i.e. " \tjava\t Script:alert")

            // Some control characters (\t, \n) are discarded in browser, but let's just reject it, it's an invalid URL
            if (url.Any(char.IsControl))
                throw new ArgumentException("Redirect URLs cannot contain control characters.", nameof(url));

            var target = url.TrimStart(' ');
            var colon = target.IndexOf(':');
            if (colon < 0)
                return; // must be relative or scheme-relative, both are always fine

            var scheme = target.Substring(0, colon);
            // https://url.spec.whatwg.org/#ref-for-scheme-state
            // scheme only allows ASCII alphanumeric + - ., otherwise it backtracks:
            // > 3. Otherwise, if state override is not given, set buffer to the empty string, state to no scheme state, and start over (from the first code point in input).
            foreach (var ch in scheme)
            {
                if (!(ch >= 'a' && ch <= 'z' ||
                      ch >= 'A' && ch <= 'Z' ||
                      ch >= '0' && ch <= '9' ||
                      ch == '+' || ch == '-' || ch == '.'))
                    return; // ok, will be treated as relative
            }

            if (!security.AllowedRedirectSchemes.Contains(scheme))
                throw new ArgumentException($"Redirect URL scheme '{scheme}' is not allowed by config.Security.AllowedRedirectSchemes.", nameof(url));
        }
    }
}
