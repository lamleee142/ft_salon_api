using System.Text;

namespace Core.Application.Helpers
{
    public static class CurrencyHelper
    {
        private static readonly string[] Units = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] Tens = { string.Empty, "mười", "hai mươi", "ba mươi", "bốn mươi", "năm mươi", "sáu mươi", "bảy mươi", "tám mươi", "chín mươi" };
        private static readonly string[] Scales = { string.Empty, "nghìn", "triệu", "tỷ" };

        public static string NumberToVietnameseWords(long number)
        {
            if (number == 0)
                return "không đồng";

            if (number < 0)
                return "âm " + NumberToVietnameseWords(Math.Abs(number));

            var result = new StringBuilder();
            int scaleIndex = 0;

            while (number > 0)
            {
                int group = (int)(number % 1000);
                number /= 1000;

                if (group > 0)
                {
                    string groupText = ConvertThreeDigits(group);
                    if (scaleIndex > 0)
                        groupText += " " + Scales[scaleIndex];
                    if (result.Length > 0)
                        result.Insert(0, " " + groupText);
                    else
                        result.Insert(0, groupText);
                }

                scaleIndex++;
            }

            result.Append(" đồng");
            return char.ToUpper(result[0]) + result.ToString(1, result.Length - 1);
        }

        private static string ConvertThreeDigits(int number)
        {
            var result = new StringBuilder();

            int hundreds = number / 100;
            int tensAndUnits = number % 100;
            int tens = tensAndUnits / 10;
            int units = tensAndUnits % 10;

            if (hundreds > 0)
            {
                result.Append(Units[hundreds] + " trăm");
                if (tensAndUnits > 0)
                    result.Append(" ");
            }

            if (tensAndUnits == 0)
                return result.ToString();

            if (tensAndUnits < 10)
            {
                if (tensAndUnits == 5 && hundreds > 0)
                    result.Append("lăm");
                else
                    result.Append(Units[units]);
            }
            else if (tensAndUnits == 10)
            {
                result.Append("mười");
            }
            else if (tensAndUnits < 20)
            {
                result.Append("mười " + (units == 5 ? "lăm" : Units[units]));
            }
            else
            {
                result.Append(Tens[tens]);
                if (units > 0)
                {
                    result.Append(" ");
                    if (units == 1)
                        result.Append("mốt");
                    else if (units == 5)
                        result.Append("lăm");
                    else
                        result.Append(Units[units]);
                }
            }

            return result.ToString();
        }
    }
}
