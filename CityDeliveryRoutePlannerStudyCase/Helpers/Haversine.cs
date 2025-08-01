using CityDeliveryRoutePlannerStudyCase.Models;

namespace CityDeliveryRoutePlannerStudyCase.Helpers
{
    public static class Haversine
    {
        const double R = 6371;
        public static double Distance(DeliveryPoint deliveryPoint1, DeliveryPoint deliveryPoint2)
        {
            double dLat = toRadian(deliveryPoint2.Lat - deliveryPoint1.Lat);
            double dLon = toRadian(deliveryPoint2.Lon - deliveryPoint1.Lon);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(toRadian(deliveryPoint1.Lat)) * Math.Cos(toRadian(deliveryPoint2.Lon)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Asin(Math.Min(1, Math.Sqrt(a)));
            double d = R * c;

            return d;
        }
        private static double toRadian(double val)
        {
            return Math.PI / 180 * val;
        }
    }
}
