using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    internal class User
    {
        public int health = 7;

        public List<string> wrongQuotes = new List<string>
        {
            "HAHA!",
            "FORTSÄTT SÅHÄR SÅ FÖRLORAR DU",
            "AJ AJ AJ, DET VAR INTE BRA",
            "GE UPP BARA",
            "VAR DET VERKLIGEN DITT BÄSTA?",
            "DET HÄR SER INTE BRA UT",
            "INTE DIN DAG IDAG VA?",
            "DET DÄR KUNDE GÅTT MYCKET BÄTTRE"
        };

        public Random rand = new Random();


        public void Guess(string randomWord)
        {
            Console.WriteLine("Välkommen till GISSA GUBBEN");
            Console.WriteLine("Gissa en bokstav");
            Console.WriteLine($"Liv: {health}");

            int healthLevel = 0;


                //Lets the user guess a letter
                while (health > 0)
                {
                    

                    //char guess = char.Parse(Console.ReadLine());
                
                    //Checks if guess is null or empty, prints error if true (AI)
                    //_________________________
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input))
                    {
                        Console.WriteLine("Du måste skriva en bokstav");
                        continue;
                    }
                    char guess = input[0];
                //_________________________

                    //Checks if user input is less than 1 character, prints error if false
                    if (input.Length > 1)
                    {
                        Console.WriteLine("Skriv bara in EN bokstav!");
                        continue;
                    }

                    if (randomWord.Contains(input))
                    {
                        Console.WriteLine("Rätt");
                        healthLevel++;
                        if (healthLevel == randomWord.Length)
                        {
                            Console.WriteLine("Du vann!");
                            break;
                        }
                    
                    }
                    else
                    {
                        health--;
                        switch (health)
                        {
                            case 7:
                                Console.WriteLine("+---+\r\n  |   |\r\n      |\r\n      |\r\n      |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 6:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n      |\r\n      |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 5:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n  |   |\r\n      |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 4:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n /|   |\r\n      |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 3:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n /|\\  |\r\n      |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 2:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n /|\\  |\r\n /    |\r\n      |\r\n=========''', '''");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 1:
                                Console.Clear();
                                Console.WriteLine("+---+\r\n  |   |\r\n  O   |\r\n /|\\  |\r\n / \\  |\r\n      |\r\n=========''']");
                                Console.WriteLine(wrongQuotes[rand.Next(wrongQuotes.Count)]);
                                Console.WriteLine($"Liv: {health}");


                                break;

                            case 0:
                                Console.WriteLine("DU FÖRLORA!!!!");
                                break;
                        }

                    }


                }

        }

        
    }
}
