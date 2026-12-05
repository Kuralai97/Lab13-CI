namespace Discount.Core;

// Тапсырыс сомасы бойынша жеңілдік (8-зертханалық жұмыс, вариант 3):
//   5000 тг-ге дейін — 0 %, 5000-нан 20000 тг-ге дейін — 5 %, 20000 тг-ден жоғары — 10 %
public static class DiscountCalculator
{
    public static int GetPercent(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сома теріс болмауы керек");
        if (amount <= 5000)
            return 0;
        if (amount <= 20000)
            return 5;
        return 10;
    }

    public static int ParseAmount(string text)
    {
        if (!int.TryParse(text, out int amount))
            throw new FormatException("Сома сан болуы керек");
        return amount;
    }
}
