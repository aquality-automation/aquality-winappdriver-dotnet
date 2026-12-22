using Aquality.WinAppDriver.Configurations;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Remote;
using System;

namespace Aquality.WinAppDriver.Applications
{
    public class WindowHandleApplicationFactory : ApplicationFactory
    {
        private const string WindowHandleCapability = "appTopLevelWindow";
        private readonly Uri driverServerUri;
        private readonly Func<WincoreDriver, string> getWindowHandleFunction;
        private readonly bool isRemote;

        public WindowHandleApplicationFactory(Uri driverServerUri, Func<WincoreDriver, string> getWindowHandleFunction)
            : base()
        {
            this.driverServerUri = driverServerUri;
            this.getWindowHandleFunction = getWindowHandleFunction;
            isRemote = AqualityServices.Get<IApplicationProfile>().IsRemote;
        }

        public override IWindowsApplication Application
        {
            get
            {
                var messageKey = isRemote ? "loc.application.driver.service.remote" : "loc.application.driver.service.local.start";
                LocalizedLogger.Info(messageKey, driverServerUri);
                return GetApplication(driverServerUri);
            }
        }

        protected override IWindowsApplication GetApplication(Uri driverServerUri)
        {
            WincoreDriver rootSession = null;

            WincoreDriver GetOrCreateRootSession()
            {
                if (rootSession?.SessionId == null)
                {
                    rootSession = base.GetRootSession(driverServerUri);
                }

                return rootSession;
            }

            WincoreDriver CreateAttachedSession()
            {
                var options = DriverSettings.AppiumOptions;
                options.App = null;
                options.AddAdditionalAppiumOption(
                    WindowHandleCapability,
                    getWindowHandleFunction(GetOrCreateRootSession()));

                return CreateSession(driverServerUri, options);
            }

            var application = new Application(CreateAttachedSession, GetOrCreateRootSession);

            // Register the shared root session with Application so Quit() owns its cleanup.
            _ = application.RootSession;

            return application;
        }

        protected override WincoreDriver GetApplicationSession(Uri driverServerUri)
        {
            var options = DriverSettings.AppiumOptions;
            options.App = null;
            options.AddAdditionalAppiumOption(WindowHandleCapability, getWindowHandleFunction(GetRootSession(driverServerUri)));
            return CreateSession(driverServerUri, options);
        }

        protected override WincoreDriver CreateSession(Uri driverServerUri, AppiumOptions appliumOptions)
        {
            var session = base.CreateSession(driverServerUri, appliumOptions);
            if (isRemote)
            {
                session.FileDetector = new LocalFileDetector();
            }
            return session;
        }
    }
}
