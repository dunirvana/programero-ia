public class FreightCalculator
{
    public decimal Calc(Order o)
    {
        decimal f = 0;
        if (o.State == "SP" || o.State == "RJ" || o.State == "MG")
            f = 15;
        else
            f = 25;
        if (o.Weight > 30)
            f = f + (o.Weight - 30) * 1.2m;
        if (o.Total > 500 && o.Customer.Type == 2)
            f = 0;
        if (DateTime.Today.Month == 11)
            f = f * 0.5m;
        return Math.Round(f, 2);
    }
}
