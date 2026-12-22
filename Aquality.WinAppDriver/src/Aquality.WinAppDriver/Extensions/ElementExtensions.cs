using Aquality.Selenium.Core.Elements;
using Aquality.WinAppDriver.Elements.Interfaces;
using System.Reflection;

namespace Aquality.WinAppDriver.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="IElement"/> classes.
    /// </summary>
    internal static class ElementExtensions
    {
        /// <summary>
        /// element.GetType().Name provides a non-localized name; 
        /// ElementType property is localized, but has the protected access and is not defined in the IElement interface.
        /// So current method allows to get ElementType if the current element is assignable from <see cref="Element"/>
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        internal static string GetElementType(this IElement element)
        {
            string elementType = null;
            if (element is Element)
            {
#pragma warning disable S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
                elementType = element.GetType().GetProperty("ElementType", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(element).ToString();
#pragma warning restore S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
            }

            return elementType ?? element.GetType().Name;
        }
    }
}
