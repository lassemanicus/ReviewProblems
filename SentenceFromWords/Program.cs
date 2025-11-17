using System;
using System.Text;

namespace SentenceFromWords
{
    class Program
    {
        static void Main(string[] args)
        {
          
            var sentenceBuilder = new StringBuilder();
            var isFirstWord = true;
            
            Console.WriteLine("Enter the words of a sentence (empty line to finish):");

            while (true)
            {
                var word = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(word))
                    break;

                if (!isFirstWord)
                    sentenceBuilder.Append(' ');

                sentenceBuilder.Append(word);
                isFirstWord = false;
            }

            Console.WriteLine("Your sentence:");
            Console.WriteLine(sentenceBuilder.ToString());
        }
    }
}