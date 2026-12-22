using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Aquality.Selenium.Core.Applications;
using Aquality.Selenium.Core.Configurations;
using Aquality.Selenium.Core.Localization;
using Aquality.WinAppDriver.Actions;
using OpenQA.Selenium;
using WincoreDriver = OpenQA.Selenium.Appium.Windows.WincoreDriver;

namespace Aquality.WinAppDriver.Applications
{
    /// <summary>
    /// Provides functionality to work with Windows application via WinAppDriver.  
    /// </summary>
    public class Application : IWindowsApplication
    {
        private TimeSpan implicitWait;
        private WincoreDriver applicationSession;
        private WincoreDriver rootSession;
        private readonly Func<WincoreDriver> createApplicationSession;
        private readonly Func<WincoreDriver> createDesktopSession;

        /// <summary>
        /// Instantiate application.
        /// </summary>
        /// <param name="createApplicationSession">Function to create an instance of WinAppDriver for current application</param>
        /// <param name="createRootSession">Function to create an instance of WinAppDriver for desktop session</param>
        public Application(Func<WincoreDriver> createApplicationSession, Func<WincoreDriver> createRootSession)
        {
            this.createApplicationSession = createApplicationSession;
            this.createDesktopSession = createRootSession;
            Logger = AqualityServices.LocalizedLogger;
            KeyboardActions = AqualityServices.KeyboardActions;
            MouseActions = AqualityServices.MouseActions;
            var timeoutConfiguration = AqualityServices.Get<ITimeoutConfiguration>();
            implicitWait = timeoutConfiguration.Implicit;
        }

        private ILocalizedLogger Logger { get; }

        WebDriver IApplication.Driver => Driver;

        public virtual WincoreDriver Driver
        {
            get
            {
                if (!IsSessionStarted(applicationSession))
                {
                    var session = createApplicationSession();
                    Logger.Info("loc.application.ready");
                    SetImplicitWaitTimeoutOrThrow(session, implicitWait);
                    applicationSession = session;
                }
                return applicationSession;
            }
        }

        public virtual IKeyboardActions KeyboardActions { get; }

        public virtual IMouseActions MouseActions { get; }

        public virtual WincoreDriver RootSession
        {
            get
            {
                if (!IsSessionStarted(rootSession))
                {
                    var session = createDesktopSession();
                    SetImplicitWaitTimeoutOrThrow(session, implicitWait);
                    rootSession = session;
                }
                return rootSession;
            }
        }

        public virtual bool IsStarted => IsSessionStarted(applicationSession) || IsSessionStarted(rootSession);

        public virtual bool IsRootSessionStarted => IsSessionStarted(rootSession);

        public virtual bool IsApplicationSessionStarted => IsSessionStarted(applicationSession);

        private static bool IsSessionStarted(WincoreDriver session) => session?.SessionId != null;

        private static void SetImplicitWaitTimeoutOrThrow(WincoreDriver session, TimeSpan timeout)
        {
            try
            {
                session.Manage().Timeouts().ImplicitWait = timeout;
            }
            catch
            {
                session.Quit();
                throw;
            }
        }

        /// <summary>
        /// Sets WinAppDriver ImplicitWait timeout. 
        /// Default value: <see cref="ITimeoutConfiguration.Implicit"/>.
        /// </summary>
        /// <param name="timeout">Desired Implicit wait timeout.</param>
        public virtual void SetImplicitWaitTimeout(TimeSpan timeout)
        {
            if (timeout != implicitWait)
            {
                if (rootSession != null)
                {
                    RootSession.Manage().Timeouts().ImplicitWait = timeout;
                }
                if (applicationSession != null)
                {
                    Driver.Manage().Timeouts().ImplicitWait = timeout;
                }
                implicitWait = timeout;
            }
        }

        /// <summary>
        /// Quit application.
        /// </summary>
        public virtual void Quit()
        {
            Logger.Info("loc.application.quit");
            applicationSession?.Quit();
            rootSession?.Quit();
        }

        public virtual IWindowsApplication Launch()
        {
            var launchedAppTitle = Driver.Title;
            AqualityServices.Logger.Debug(launchedAppTitle);
            return this;
        }

        public virtual object ExecuteScript(string script, IDictionary<string, object> parameters, bool inRootSession = false)
        {
            var parametersString = string.Join(",", parameters.Select(param => $"{Environment.NewLine}{param.Key}: {JsonSerializer.SerializeToNode(param.Value)}"));
            Logger.Info("loc.application.execute.script", script, parametersString);
            var result = (inRootSession ? RootSession : Driver).ExecuteScript(script, parameters);
            if (result != null)
            {
                Logger.Debug(JsonSerializer.SerializeToNode(result)?.ToString());
            }
            return result;
        }
    }
}
