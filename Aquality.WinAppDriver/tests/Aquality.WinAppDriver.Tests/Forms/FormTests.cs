using NUnit.Framework;

namespace Aquality.WinAppDriver.Tests.Forms
{
    public class FormTests : AbstractFormTests
    {
        protected override string ExpectedElementType => "Форма";

        protected override ICalculatorForm CalculatorForm { get; }

        protected override ITestForm TestForm { get; }

        public FormTests()
        {
            CalculatorForm = new CalculatorForm();
            TestForm = new TestForm(Locator, PageName);
        }

        [Test]
        public void Should_SaveAndCompareDump()
        {
            CalculatorForm.OneButton.Click();
            CalculatorForm.PlusButton.Click();
            Assert.That(() => CalculatorForm.Dump.Save(), Throws.Nothing, "Dump should be saved without errors");
            Assert.That(() => CalculatorForm.Dump.Compare(), Is.EqualTo(0), "Dump should have no difference right after the saving");
            CalculatorForm.TwoButton.Click();
            CalculatorForm.EqualsButton.Click();
            Assert.That(CalculatorForm.ResultsBox.Value, Does.Contain("3"));
            Assert.That(() => CalculatorForm.Dump.Compare(), Is.GreaterThan(0), "Dump should have differences after some calculations");
        }
    }
}