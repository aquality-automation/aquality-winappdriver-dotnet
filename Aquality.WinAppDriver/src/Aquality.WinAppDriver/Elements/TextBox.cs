using Aquality.WinAppDriver.Elements.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using System;
using ElementState = Aquality.Selenium.Core.Elements.ElementState;

namespace Aquality.WinAppDriver.Elements
{
    /// <summary>
    /// Defines TextBox UI element.
    /// </summary>
    public class TextBox : Element, ITextBox
    {
        protected internal TextBox(
            By locator,
            string name,
            Func<ISearchContext> searchContextSupplier = null,
            Func<WincoreDriver> customSessionSupplier = null,
            ElementState elementState = ElementState.ExistsInAnyState)
            : base(locator, name, searchContextSupplier, customSessionSupplier, elementState)
        {
        }

        public string Value => GetValue(secret: false);

        protected override string ElementType => LocalizationManager.GetLocalizedMessage("loc.text.field");

        public string GetValue(bool secret = false)
        {            
            return GetProperty("Value", secret);
        }

        public void ClearAndType(string value, bool secret = false)
        {
            LogElementAction("loc.text.clearing");
            LogElementAction("loc.text.typing", secret ? SecretMask : value);
            DoWithRetry(() =>
            {
                GetElement().Clear();
                GetElement().SendKeys(value);
            });
        }

        public void Type(string value, bool secret = false)
        {
            LogElementAction("loc.text.typing", secret ? SecretMask : value);
            DoWithRetry(() => GetElement().SendKeys(value));
        }
    }
}
