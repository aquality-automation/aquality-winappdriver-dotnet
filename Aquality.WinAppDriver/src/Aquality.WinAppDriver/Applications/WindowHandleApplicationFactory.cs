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
            Application application = null;
            WincoreDriver CreateAttachedSession() => GetApplicationSession(driverServerUri, () => application.RootSession);

            application = new Application(CreateAttachedSession, () => GetRootSession(driverServerUri));
            return application;
        }

        /// <summary>
        /// Creates an application session attached to a window. Invoke <paramref name="rootSessionSupplier"/>
        /// when the window handle should be discovered through the application's shared root session.
        /// </summary>
        /// <param name="driverServerUri">Appium server URI.</param>
        /// <param name="rootSessionSupplier">Gets the root session owned by the application.</param>
        /// <returns>The session attached to the selected window.</returns>
        protected virtual WincoreDriver GetApplicationSession(Uri driverServerUri, Func<WincoreDriver> rootSessionSupplier)
        {
            var options = DriverSettings.AppiumOptions;
            options.App = null;
            options.AddAdditionalAppiumOption(WindowHandleCapability, getWindowHandleFunction(rootSessionSupplier()));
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
