namespace Core.Application.Helpers
{
    public static class MapHelper
    {
        // Bán kính Trái đất theo mét
        private const double EarthRadius = 6371000;

        /// <summary>
        /// Tính khoảng cách giữa hai điểm Lat/Lng theo mét.
        /// </summary>
        /// <param name="lat1">Vĩ độ điểm 1.</param>
        /// <param name="lng1">Kinh độ điểm 1.</param>
        /// <param name="lat2">Vĩ độ điểm 2.</param>
        /// <param name="lng2">Kinh độ điểm 2.</param>
        /// <returns>Khoảng cách theo mét.</returns>
        public static double HaversineDistance(double lat1, double lng1, double lat2, double lng2)
        {
            // Đổi sang radian
            var dLat = DegreeToRadian(lat2 - lat1);
            var dLon = DegreeToRadian(lng2 - lng1);
            lat1 = DegreeToRadian(lat1);
            lat2 = DegreeToRadian(lat2);

            // Áp dụng công thức Haversine
            var a = (Math.Sin(dLat / 2) * Math.Sin(dLat / 2)) + (Math.Sin(dLon / 2) * Math.Sin(dLon / 2) * Math.Cos(lat1) * Math.Cos(lat2));
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // Trả về khoảng cách theo mét
            return EarthRadius * c;
        }

        /// <summary>
        /// Chuyển đổi độ sang radian.
        /// </summary>
        /// <param name="degree">Góc theo độ.</param>
        /// <returns>Góc theo radian.</returns>
        private static double DegreeToRadian(double degree)
        {
            return degree * Math.PI / 180.0;
        }
    }
}
