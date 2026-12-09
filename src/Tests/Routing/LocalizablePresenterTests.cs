using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DotVVM.Framework.Routing;
using DotVVM.Framework.Configuration;
using DotVVM.Framework.Hosting;
using System.Threading.Tasks;
using DotVVM.Framework.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DotVVM.Framework.Tests.Routing
{
    [TestClass]
    public class LocalizablePresenterTests
    {

        [TestMethod]
        public void LocalizablePresenter_RedirectsOnInvalidLanguageCode()
        {
            var config = DotvvmConfiguration.CreateDefault();
            var presenterFactory = LocalizablePresenter.BasedOnParameter("Lang");

            config.RouteTable.Add("Test", "test/Lang", "test", new { Lang = "en" }, presenterFactory);

            var context = DotvvmTestHelper.CreateContext(config);
            context.Parameters["Lang"] = "cz";
            context.Route = config.RouteTable.First();

            var httpRequest = new TestHttpContext();
            httpRequest.Request = new TestHttpRequest(httpRequest) { PathBase = "" };
            httpRequest.Request.Headers.Add(HostingConstants.SpaContentPlaceHolderHeaderName, new string[0]);

            context.HttpContext = httpRequest;
            var localizablePresenter = presenterFactory(config.ServiceProvider);

            Assert.ThrowsException<DotvvmInterruptRequestExecutionException>(() =>
                localizablePresenter.ProcessRequest(context));
        }

        [DataTestMethod]
        [DataRow("en-x-dotvvm")]
        [DataRow("ENUS")]
        public void LocalizablePresenter_RejectsUnlistedCultureNames(string cultureName)
        {
            var config = DotvvmConfiguration.CreateDefault();
            var context = DotvvmTestHelper.CreateContext(config);
            context.Parameters["Lang"] = cultureName;
            context.Query = new TestQueryCollection { ["Lang"] = cultureName };

            var parameterPresenter = LocalizablePresenter.BasedOnParameter("Lang", redirectWhenNotFound: false)(config.ServiceProvider);
            var queryPresenter = LocalizablePresenter.BasedOnQuery("Lang", redirectWhenNotFound: false)(config.ServiceProvider);

            Assert.AreEqual(cultureName, Assert.ThrowsException<CultureNotFoundException>(() => parameterPresenter.ProcessRequest(context)).InvalidCultureName);
            Assert.AreEqual(cultureName, Assert.ThrowsException<CultureNotFoundException>(() => queryPresenter.ProcessRequest(context)).InvalidCultureName);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task LocalizablePresenter_AcceptsCultureNamesIgnoringCase(bool useQuery)
        {
            var context = DotvvmTestHelper.CreateContext(requestType: DotvvmRequestType.Unknown);
            context.Parameters["Lang"] = "EN-us";
            context.Query = new TestQueryCollection { ["Lang"] = "EN-us" };

            var presenterFactory = useQuery ? LocalizablePresenter.BasedOnQuery("Lang") : LocalizablePresenter.BasedOnParameter("Lang");
            var request = presenterFactory(context.Services).ProcessRequest(context);

            await Assert.ThrowsExceptionAsync<DotvvmInterruptRequestExecutionException>(() => request);
            Assert.AreEqual(405, context.HttpContext.Response.StatusCode);
            Assert.AreEqual("en-US", CultureInfo.CurrentCulture.Name);
            Assert.AreEqual("en-US", CultureInfo.CurrentUICulture.Name);
            Assert.IsTrue(CultureInfo.CurrentCulture.IsReadOnly);
            Assert.IsFalse(CultureInfo.CurrentCulture.UseUserOverride);
        }


    }
}
