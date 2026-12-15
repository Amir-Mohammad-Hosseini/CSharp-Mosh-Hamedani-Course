namespace WorkWithStrings
{
    public class StringUtility
    {
        public static string SummerizeText(string text, int maxLength = 20)
        {
            if (text.Length < maxLength)
            {
                return text;
            }
            else
            {
                var words = text.Split(" ");
                var totalCharacters = 0;
                var summaryWords = new List<string>();

                foreach (var word in words)
                {
                    if (totalCharacters < maxLength)
                    {
                        totalCharacters += word.Length + 1;
                        summaryWords.Add(word);
                    }
                }

                var summaryText = String.Join(" ", summaryWords) + "...";
                return summaryText;
            }

        }
    }
}
