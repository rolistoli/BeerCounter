namespace BeerCounter.App.Utilities;

public static class BeerText
{
    public static string Format(int quantity)
    {
        return quantity == 1 ? "1 cerveja" : $"{quantity} cervejas";
    }
}
