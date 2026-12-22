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
            WincoreDriver CreateAttachedSession() => GetApplicationSession(driverServerUri, application.RootSession);

            application = new Application(CreateAttachedSession, () => GetRootSession(driverServerUri));

            try
            {
                _ = application.RootSession;
            }
            catch (Exception initializationException)
            {
                try
                {
                    application.Quit();
                }
                catch (Exception cleanupException)
                {
                    initializationException.Data["RootSessionCleanupException"] = cleanupException;
                }

                throw;
            }

            return application;
        }

        /// <summary>
        /// Creates an application session attached to a window discovered through the shared root session.
        /// Override this method to customize attached-session creation in this factory.
        /// </summary>
        /// <remarks>Window-handle factories call this overload instead of the one-parameter
        /// <see cref="ApplicationFactory.GetApplicationSession(Uri)"/> hook used by other factories.</remarks>
        /// <param name="driverServerUri">Appium server URI.</param>
        /// <param name="rootSession">The root session owned by the application.</param>
        /// <returns>The session attached to the selected window.</returns>
        protected virtual WincoreDriver GetApplicationSession(Uri driverServerUri, WincoreDriver rootSession)
        {
            var options = DriverSettings.AppiumOptions;
            options.App = null;
            options.AddAdditionalAppiumOption(WindowHandleCapability, getWindowHandleFunction(rootSession));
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
