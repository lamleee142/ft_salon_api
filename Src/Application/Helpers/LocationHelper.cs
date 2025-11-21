namespace Core.Application.Helpers
{
    public static class LocationHelper
    {
        public static (string Prefix, string Name) SplitProvinceName(string provinceName)
        {
            var pattern = @"^(Tỉnh|Thành ?[pP]hố)\s+(.+)$";
            var match = Regex.Match(provinceName, pattern, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var prefix = match.Groups[1].Value;
                var name = match.Groups[2].Value;
                return (prefix, name);
            }

            return (string.Empty, provinceName);
        }

        public static (string Prefix, string Name) SplitDistrictName(string districtName)
        {
            var pattern = @"^(Quận|Huyện|Thị ?[xX]ã|Thành ?[pP]hố)\s+(.+)$";
            var match = Regex.Match(districtName, pattern, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var prefix = match.Groups[1].Value;
                var name = match.Groups[2].Value;
                return (prefix, name);
            }

            return (string.Empty, districtName);
        }

        public static (string Prefix, string Name) SplitWardName(string wardName)
        {
            var pattern = @"^(Phường|Xã|Thị ?[tT]rấn)\s+(.+)$";
            var match = Regex.Match(wardName, pattern, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var prefix = match.Groups[1].Value;
                var name = match.Groups[2].Value;
                return (prefix, name);
            }

            return (string.Empty, wardName);
        }
    }
}
