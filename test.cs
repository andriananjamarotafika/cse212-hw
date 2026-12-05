using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {

        void Permutations(string letters, string word = "")
        {
            if (letters.Length == 0)
            {
                Console.WriteLine(word);
            }
            else
            {
                for (var i = 0; i < letters.Length; i++)
                {
                    var lettersLeft = letters.Remove(i, 1);
                    Permutations(lettersLeft, word + letters[i]);
                }
            }
        }
        Permutations("ABC");

    }


}

