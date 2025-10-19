using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    internal class WordList
    {
        string Wordlist = "Wordlist.txt";

        List<string> ListOfWords;

        //Create a list of all the words in the textfile (AI)
        public WordList()
        {
            ListOfWords = new List<string>(File.ReadAllLines(Wordlist));
        }

        //Return a random word from the list
        public string RandomWord()
        {
            Random rand = new Random();
            return ListOfWords[rand.Next(ListOfWords.Count)];
        }
    }
}
