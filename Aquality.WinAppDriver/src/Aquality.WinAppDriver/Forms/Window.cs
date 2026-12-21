using Aquality.WinAppDriver.Applications;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using WincoreDriverSupplier = System.Func<OpenQA.Selenium.Appium.Windows.WincoreDriver>;

namespace Aquality.WinAppDriver.Forms
{
    /// <summary>
    /// Defines base class for a separate window of any application.
    /// </summary>
    public abstract class Window : Form
    {
        /// <summary>
        /// Constructor with parameters.
        /// </summary>
        /// <param name="locator">Unique locator of the window.</param>
        /// <param name="name">Name of the window.</param>
        /// <param name="customSessionSupplier">Custom WinAppDriver session supplier.</param>
        protected Window(By locator, string name, WincoreDriverSupplier customSessionSupplier = null) 
            : base(locator, name, customSessionSupplier: ResolveWindowsSessionSupplier(customSessionSupplier))
        {
        }

        /// <summary>
        /// Returns native handle of the current window. 
        /// If the window element is top level window, this value could be used to start the driver for already running application, e.g.:
        /// class CoreChromeWindow(WincoreDriver rootSession) : Window(MobileBy.ClassName("Chrome_WidgetWin_1"), nameof(CoreChromeWindow), () => rootSession)
        /// AqualityServices.SetWindowHandleApplicationFactory(rootSession => new CoreChromeWindow(rootSession).NativeWindowHandle);
        /// </summary>
        public string NativeWindowHandle => ActionRetrier.DoWithRetry(() => GetProperty("NativeWindowHandle"), new List<Type>{ typeof(NoSuchElementException) });

        private static WincoreDriverSupplier ResolveWindowsSessionSupplier(WincoreDriverSupplier customSessionSupplier)
        {
            return customSessionSupplier ?? (() => AqualityServices.Application.RootSession);
        }

        protected override string ElementType => LocalizationManager.GetLocalizedMessage("loc.window");
    }
}
