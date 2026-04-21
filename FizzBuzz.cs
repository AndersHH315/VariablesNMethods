public class FizzBuzz
{
    public string fizzbuzz(int x, int y, int n)
    {
        for(int i = 1; i <= n; i++)
        {
            if(i % x == 0 && i % y == 0)
                Console.WriteLine("FizzBuzz");
            else if(i % x == 0)
                Console.WriteLine("Fizz");
            else if(i % y == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(i);
                
        }
        
        return " ";
    }
}