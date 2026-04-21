public class GuessNumber
    {
        public string GuessNmb()
        {
            var rnumber = new Random();
            int nmb = rnumber.Next(0, 26);
            int guess = 0, tries = 0;
                Console.WriteLine("Guess the randomized number! Its between 1-25!");
                while (guess != nmb)
                {
                    guess = Convert.ToInt32(Console.ReadLine());

                if (guess == nmb)
                {
                    tries++;
                    Console.WriteLine("You guessed it! Took you this amount of tries: " + tries);
                }
                else if (Math.Abs(guess - nmb) >= 15)
                {
                    Console.WriteLine("Its Very Cold!");
                }
                else if (Math.Abs(guess - nmb) >= 10)
                {
                        Console.WriteLine("Its Cold!");
                }
                else if (Math.Abs(guess - nmb) <= 3)
                {
                    Console.WriteLine("It Very Hot!");
                }
                else if (Math.Abs(guess - nmb) <= 8)
                {
                    Console.WriteLine("It Burns!");
                }
                tries++;
            }
        return "";

    }
}

