public class InstallmentCalculator
{
    public List<double> Split(double total, int installments)
    {
        var value = Math.Round(total / installments, 2);
        var result = new List<double>();
        for (var i = 0; i < installments; i++)
            result.Add(value);
        return result;
    }
}
