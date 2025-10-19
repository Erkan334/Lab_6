namespace Lab_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WordList words = new WordList();
            User user1 = new User();

            string randomWord = words.RandomWord();

            //Console.WriteLine(randomWord);

            user1.Guess(randomWord);
            
        }
        
    }
}
