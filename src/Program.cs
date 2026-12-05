namespace Readability
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? text;

            do
            {
                Console.Write("Enter the text: ");
                text = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(text));

            char[] letters = text.ToArray();

            double letter = Convert.ToDouble(CountLetter(letters, text));
            double word = Convert.ToDouble(CountWord(letters, text) + 1);
            double sentence = Convert.ToDouble(CountSentence(letters, text));

            double L = (letter / word) * 100;

            double S = (sentence / word) * 100;

            double index = 0.0588 * L - 0.296 * S - 15.8;

            int grade = (int)Math.Round(index);

            if (grade >= 16)
                Console.WriteLine("Grade 16+");
            else if (grade < 1)
                Console.WriteLine("Before Grade 1");
            else
                Console.WriteLine($"Grade {grade}");
        }

        /// <summary>
        /// Counts the total number of alphabetic characters in the text.
        /// </summary>
        static int CountLetter(char[] letters, string text)
        {
            int letter = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(letters[i]))
                {
                    letter++;
                }
            }
            return letter;
        }

        /// <summary>
        /// Counts the number of space characters used to separate words.
        /// </summary>
        static int CountWord(char[] letters, string text)
        {
            int word = 0;
            foreach (var item in letters)
            {
                if (item == ' ')
                {
                    word++;
                }
            }
            return word;
        }

        /// <summary>
        /// Counts the number of sentences based on terminal punctuation (., !, ?).
        /// </summary>
        static int CountSentence(char[] letters, string text)
        {
            int sentence = 0;
            foreach (var item in letters)
            {
                if (item == '!' || item == '.' || item == '?')
                {
                    sentence++;
                }
            }
            return sentence;
        }
    }
}
