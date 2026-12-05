using Discount.Core;
using NUnit.Framework;

namespace Discount.Tests;

// Барлық тест — регрессиялық жиынтық (Regression).
// Ең маңыздылары қосымша Smoke санатында: олар бірінші, жылдам іске қосылады.
[Category("Regression")]
public class DiscountTests
{
    [TestCase(2500, 0, TestName = "TC03_2500тг_0%", Category = "Smoke")]
    [TestCase(12000, 5, TestName = "TC07_12000тг_5%", Category = "Smoke")]
    [TestCase(30000, 10, TestName = "TC11_30000тг_10%", Category = "Smoke")]
    [TestCase(0, 0, TestName = "TC01_0тг_0%")]
    [TestCase(1, 0, TestName = "TC02_1тг_0%")]
    [TestCase(4999, 0, TestName = "TC04_4999тг_0%")]
    [TestCase(5000, 5, TestName = "TC05_5000тг_5%")]
    [TestCase(5001, 5, TestName = "TC06_5001тг_5%")]
    [TestCase(19999, 5, TestName = "TC08_19999тг_5%")]
    [TestCase(20000, 5, TestName = "TC09_20000тг_5%")]
    [TestCase(20001, 10, TestName = "TC10_20001тг_10%")]
    public void GetPercent_ValidAmount(int amount, int expected)
    {
        Assert.That(DiscountCalculator.GetPercent(amount), Is.EqualTo(expected));
    }

    [TestCase(-100, TestName = "TC13_минус100тг_қате", Category = "Smoke")]
    [TestCase(-1, TestName = "TC12_минус1тг_қате")]
    public void GetPercent_NegativeAmount_Throws(int amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DiscountCalculator.GetPercent(amount));
    }

    [TestCase("abc", TestName = "TC14_abc_қате")]
    [TestCase("", TestName = "TC15_бос_жол_қате")]
    [TestCase("12а", TestName = "TC16_12а_қате")]
    public void ParseAmount_NotNumber_Throws(string text)
    {
        Assert.Throws<FormatException>(() => DiscountCalculator.ParseAmount(text));
    }

    [TestCase("7500", 7500, TestName = "TC17_мәтін_7500")]
    public void ParseAmount_Number(string text, int expected)
    {
        Assert.That(DiscountCalculator.ParseAmount(text), Is.EqualTo(expected));
    }
    
    // REG-01: 5000 тг-де жеңілдік 0 % болып кеткен регрессия қайталанбауы үшін.
    // Smoke санатына қосылды, енді мұндай қатені алғашқы тексеру табады.
    [TestCase(5000, 5, TestName = "REG01_5000тг_5%", Category = "Smoke")]
    public void Regression_Boundary5000(int amount, int expected)
    {
        Assert.That(DiscountCalculator.GetPercent(amount), Is.EqualTo(expected));
    }
}
