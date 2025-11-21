namespace Core.Application.Helpers
{
    public static class SearchHelper
    {
        public static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var words = input.Split(new[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new List<string>();
            var baseWords = new List<string>();

            foreach (var word in words)
            {
                if (word.Equals("BLUECUT", StringComparison.OrdinalIgnoreCase))
                {
                    baseWords.Add("BL");
                    continue;
                }

                baseWords.Add(word.ToUpper().Replace(".", string.Empty));
            }

            string firstPart = baseWords[0];
            string remainingPart = string.Concat(baseWords.Skip(1).Select(w => w[0]));
            string remainingPartWithSpaces = string.Join(string.Empty, baseWords.Skip(1).Select(w => w[0]));
            string numbers = string.Concat(baseWords.Skip(1).Where(w => Regex.IsMatch(w, "\\d")));

            result.Add(firstPart + remainingPart);
            result.Add(firstPart + " " + remainingPart);
            result.Add(remainingPart);
            if (!string.IsNullOrEmpty(numbers))
            {
                result.Add(firstPart + numbers);
                result.Add(firstPart + " " + numbers);
                result.Add(numbers);
            }

            return string.Join(",", result.Distinct());
        }
    }
}
