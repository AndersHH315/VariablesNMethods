public class GrassSeedInc
{
    public decimal grassSeedInc(decimal seedCost, int lawns)
    {
        decimal sum = 0m, result = 0m;

        for (int i = 0; i < lawns; i++)
        {
            Console.WriteLine("Decide the width and length of lawn number " + (i + 1));
            var widthLength = Console.ReadLine().Split(' ');
            decimal squareMetres = decimal.Parse(widthLength[0]) * decimal.Parse(widthLength[1]);
            sum += squareMetres;
                    
        }
        Console.WriteLine("Lets see how much it will cost");
        result = sum * seedCost;
        string format = result.ToString("0.0000000");
        return Convert.ToDecimal(format);
                
    }
}