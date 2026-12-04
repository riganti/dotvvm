using System;
using DotVVM.Framework.Configuration;
using DotVVM.Framework.Hosting;
using DotVVM.Framework.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DotVVM.Framework.Tests.Runtime
{
    [TestClass]
    public class RedirectTests
    {
        private readonly IHttpRedirectService service = DotvvmTestHelper.DefaultConfig.ServiceProvider.GetRequiredService<IHttpRedirectService>();

        [DataTestMethod]
        [DataRow("javascript:example")]
        [DataRow(" JaVaScRiPt:example")]
        [DataRow("\tJaVaScRiPt:example")]
        [DataRow("javascript:")]
        [DataRow("javascript: example")]
        [DataRow("java\tscript:example")]
        [DataRow("javascript\t:example")]
        [DataRow("javascript:example")]
        [DataRow("javascript://example")]
        [DataRow("data:text/plain,example")]
        [DataRow("file:///example")]
        [DataRow("mailto:example@example.com")]
        [DataRow("mailto2:example@example.com")]
        [DataRow("mail.to:example@example.com")]
        [DataRow("mail-to:example@example.com")]
        [DataRow("mail+to:example@example.com")]
        public void DisallowedSchemeFailsBeforeWritingResponse(string url)
        {
            foreach (var method in new[] { "GET", "POST" })
            {
                var context = new TestHttpContext();
                context.Request.Method = method;
                context.Request.Headers[HostingConstants.PostBackHeaderName] = new[] { "true" };

                Assert.ThrowsException<ArgumentException>(() => service.WriteRedirectResponse(context, url));
                Assert.AreEqual(0, context.Response.StatusCode);
                Assert.AreEqual(0L, context.Response.Body.Length);
                Assert.IsFalse(context.Response.Headers.ContainsKey("Location"));
            }
        }

        [DataTestMethod]
        [DataRow("/path")]
        [DataRow("../path")]
        [DataRow("?next=app:test")]
        [DataRow("#app:test")]
        [DataRow(" //other.example/path")]
        [DataRow("HTTPS://other.example/path")]
        [DataRow("/path:path")]
        [DataRow("path%20:path")]
        [DataRow("./javascript:alert(1)")]
        public void AllowedRedirectPreservesTarget(string url)
        {
            var context = new TestHttpContext();
            service.WriteRedirectResponse(context, url);
            Assert.AreEqual(url, context.Response.Headers["Location"][0]);
        }

        [TestMethod]
        public void RedirectUsesConfiguredSchemes()
        {
            var config = DotvvmConfiguration.CreateDefault();
            var schemes = config.Security.AllowedRedirectSchemes;
            schemes.Clear();
            schemes.Add("My-App");
            config.Security.Freeze();

            var context = DotvvmTestHelper.CreateContext(config);
            context.SetRedirectResponse("my-app:example");
            Assert.AreEqual("my-app:example", context.HttpContext.Response.Headers["Location"]);
            context.SetRedirectResponse("/relative"); // relative is always considered fine
            Assert.ThrowsException<ArgumentException>(() => context.SetRedirectResponse("https://example.com"));
        }
    }
}
