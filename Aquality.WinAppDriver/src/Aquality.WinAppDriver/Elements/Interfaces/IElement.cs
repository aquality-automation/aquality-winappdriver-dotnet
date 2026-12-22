using Aquality.WinAppDriver.Elements.Actions;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using CoreElement = Aquality.Selenium.Core.Elements.Interfaces.IElement;
using IKeyboardActions = Aquality.WinAppDriver.Actions.IKeyboardActions;

namespace Aquality.WinAppDriver.Elements.Interfaces
{
    /// <summary>
    /// Describes behavior of any application element.
    /// </summary>
    public interface IElement : CoreElement
    {
        /// <summary>
        /// Provides access to WinAppDriver session used for the search and interaction with the current element.
        /// </summary>
        Func<WincoreDriver> WincoreDriverSupplier { get; }

        /// <summary>
        /// Provides access to <see cref="IKeyboardActions"/> against the current element.
        /// </summary>
        IKeyboardActions KeyboardActions { get; }

        /// <summary>
        /// Provides access to <see cref="IMouseActions"/> against the current element.
        /// </summary>
        IMouseActions MouseActions { get; }

        /// <summary>
        /// Gets current mobile element by specified <see cref="CoreElement.Locator"/>
        /// </summary>
        /// <param name="timeout">Timeout for waiting (would use default timeout from settings by default).</param>
        /// <returns></returns>
        /// <exception cref="OpenQA.Selenium.NoSuchElementException">Thrown if element was not found.</exception>
        new AppiumElement GetElement(TimeSpan? timeout = null);

        /// <summary>
        /// Gets the value of the specified attribute, using the GetAttribute or GetProperty method of AppiumElement.
        /// </summary>
        /// <param name="attr">The attribute(property) name.</param>
        /// <returns>The attribute(property) value.</returns>
        new string GetAttribute(string attr);

        /// <summary>
        /// Gets the value of the specified property, using the GetProperty method of AppiumElement.
        /// </summary>
        /// <param name="property">The property name.</param>
        /// <param name="secret">Should the property value be hidden in logs or not. False by default.</param>
        /// <returns>The property value.</returns>
        string GetProperty(string property, bool secret = false);
    }
}
