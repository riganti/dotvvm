using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DotVVM.Framework.Hosting;

namespace DotVVM.Framework.Configuration
{
    /// <summary>
    /// Contains the encryption keys for ViewModel protection.
    /// </summary>
    public class DotvvmSecurityConfiguration
    {
        /// <summary>
        /// URL schemes permitted for redirects. By default only "http" and "https" are allowed.
        /// </summary>
        [JsonPropertyName("allowedRedirectSchemes")]
        public ISet<string> AllowedRedirectSchemes => allowedRedirectSchemes;
        private readonly FreezableSet<string> allowedRedirectSchemes = new(comparer: StringComparer.OrdinalIgnoreCase) { "http", "https" };

        /// <summary>
        /// Gets or sets name of HTTP cookie used for Session ID
        /// </summary>
        [JsonPropertyName("sessionIdCookieName")]
        [DefaultValue("dotvvm_sid_{0}")]
        public string SessionIdCookieName
        {
            get => sessionIdCookieName;
            set { ThrowIfFrozen(); sessionIdCookieName = value; }
        }
        private string sessionIdCookieName = "dotvvm_sid_{0}";

        /// <summary>
        /// When enabled, uses `X-Frame-Options: SAMEORIGIN` instead of DENY
        /// </summary>
        [JsonPropertyName("frameOptionsSameOrigin")]
        public DotvvmFeatureFlag FrameOptionsSameOrigin { get; } = new("FrameOptionsSameOrigin");

        /// <summary>
        /// When enabled, does not add `X-Frame-Options: DENY` header. Enabling will force DotVVM to use SameSite=None on the session cookie
        /// </summary>
        [JsonPropertyName("frameOptionsCrossOrigin")]
        public DotvvmFeatureFlag FrameOptionsCrossOrigin { get; } = new("FrameOptionsCrossOrigin");

        /// <summary>
        /// When enabled, adds the `X-XSS-Protection: 1; mode=block` header, which enables some basic XSS filtering in browsers. This is enabled by default.
        /// </summary>
        [JsonPropertyName("xssProtectionHeader")]
        public DotvvmFeatureFlag XssProtectionHeader { get; } = new("XssProtectionHeader", true);

        /// <summary>
        /// When enabled, adds the `X-Content-Type-Options: nosniff` header, which prevents browsers from incorrectly detecting non-scripts as scripts. This is enabled by default.
        /// </summary>
        [JsonPropertyName("contentTypeOptionsHeader")]
        public DotvvmFeatureFlag ContentTypeOptionsHeader { get; } = new("ContentTypeOptionsHeader", true);

        /// <summary>
        /// Verifies Sec-Fetch headers on the GET request coming to dothtml pages. The request must have `Sec-Fetch-Dest: document` or `Sec-Fetch-Site: same-origin` if the request is for SPA. If the FrameOptionsSameOrigin is enabled, DotVVM will also allow `Sec-Fetch-Dest: frame` and if FrameOptionsCrossOrigin is enabled, DotVVM will also allow iframe from a cross-site request. This protects against cross-site page scraping.
        /// </summary>
        [JsonPropertyName("verifySecFetchForPages")]
        public DotvvmFeatureFlag VerifySecFetchForPages { get; } = new("VerifySecFetchForPages", true);

        /// <summary>
        /// Prevents requests with Sec-Fetch-Dest: empty from going through.
        /// Together with enabled <see cref="FrameOptionsSameOrigin" />, this provides defense-in-depth protection against one compromised page requesting data from other pages.
        /// Note that this option never applies to SPA pages.
        /// </summary>
        [JsonPropertyName("preventPageLoadByJavascript")]
        public DotvvmFeatureFlag PreventPageLoadByJavascript { get; } = new("PreventPageLoadByJavascript", false);

        /// <summary>
        /// Verifies Sec-Fetch headers on the POST request executing staticCommands and commands. The request must have `Sec-Fetch-Site: same-origin`. This protects again cross-site malicious requests even if SameSite cookies and CSRF tokens would fail. It also prevents websites on a subdomain to perform postbacks.
        /// </summary>
        [JsonPropertyName("verifySecFetchForCommands")]
        public DotvvmFeatureFlag VerifySecFetchForCommands { get; } = new("VerifySecFetchForCommands", true);

        /// <summary>
        /// Requires that requests to dotvvm pages always have the Sec-Fetch-* headers. This may offer a slight protection against server-side request forgery attacks and against attacks exploiting obsolete web browsers (MS IE and Apple IE)
        /// </summary>
        [JsonPropertyName("requireSecFetchHeaders")]
        public DotvvmFeatureFlag RequireSecFetchHeaders { get; } = new("RequireSecFetchHeaders", false);

        /// <summary>
        /// Include the Referrer-Policy header which disables referrers in the default configuration. Enabled by default.
        /// </summary>
        [JsonPropertyName("referrerPolicy")]
        public DotvvmFeatureFlag ReferrerPolicy { get; } = new("ReferrerPolicy", true);

        /// <summary>
        /// A delegate that is used to authorize file uploads.
        /// If the delegate returns false, HTTP 403 is returned and no files is stored.
        /// </summary>
        [JsonIgnore]
        public Func<IDotvvmRequestContext, Task<bool>>? AuthorizeFileUpload { get; set; }

        /// <summary> Value of the referrer-policy header. By default it's no-referrer, if you want referrers on your domain set this to `same-origin`. See for more info: <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Referrer-Policy" /> </summary>
        [DefaultValue("no-referrer")]
        public string ReferrerPolicyValue
        {
            get { return _defaultReferrerPolicy; }
            set { ThrowIfFrozen(); _defaultReferrerPolicy = value; }
        }
        private string _defaultReferrerPolicy = "no-referrer";

        private bool isFrozen = false;
        private void ThrowIfFrozen()
        {
            if (isFrozen)
                throw FreezableUtils.Error(nameof(DotvvmSecurityConfiguration));
        }
        public void Freeze()
        {
            this.isFrozen = true;
            this.allowedRedirectSchemes.Freeze();
            this.FrameOptionsSameOrigin.Freeze();
            this.FrameOptionsCrossOrigin.Freeze();
            this.XssProtectionHeader.Freeze();
            this.ContentTypeOptionsHeader.Freeze();
            this.VerifySecFetchForPages.Freeze();
            this.PreventPageLoadByJavascript.Freeze();
            this.VerifySecFetchForCommands.Freeze();
            this.RequireSecFetchHeaders.Freeze();
        }
    }
}
