using CityDeliveryRoutePlannerStudyCase.Helpers;
using CityDeliveryRoutePlannerStudyCase.Models;
using System.Globalization;
using System.Text.RegularExpressions;

const string LatitudePattern = @"^(\+|-)?(90(\.0+)?|[1-8]?\d(\.\d+)?)$";
const string LongitudePattern = @"^(\+|-)?(180(\.0+)?|((1[0-7]\d)|([1-9]?\d))(\.\d+)?)$";

Console.WriteLine("Depo Enlem Bilgisini Giriniz : ");
string warehouseLat = Console.ReadLine();
bool isLatitudeValid = Regex.IsMatch(warehouseLat, LatitudePattern);
while(!isLatitudeValid)
{
    Console.WriteLine("Lütfen doğru biçimde enlem bilgisi giriniz! ");
    warehouseLat = Console.ReadLine();
    isLatitudeValid = Regex.IsMatch(warehouseLat, LatitudePattern);
}
Console.WriteLine("Depo Boylam Bilgisini Giriniz : ");
string warehouseLon = Console.ReadLine();
bool isLongitudeValid = Regex.IsMatch(warehouseLon, LongitudePattern);
while (!isLongitudeValid)
{
    Console.WriteLine("Lütfen doğru biçimde boylam bilgisi giriniz! ");
    warehouseLon = Console.ReadLine();
    isLongitudeValid = Regex.IsMatch(warehouseLon, LongitudePattern);   
}



List<DeliveryPoint> deliveryPoints = GetDeliveryPoints("DeliveryPoints.csv");

List<DeliveryPoint> deliveryRoute = RoutePlanning(double.Parse(warehouseLat), double.Parse(warehouseLon), deliveryPoints);
double totalKM = CalculateTotalTourDistance(deliveryRoute);

Console.WriteLine(string.Concat("ID Listesi ",string.Join("->", deliveryRoute.Select(x => x.Id))));
Console.WriteLine(string.Concat("Toplam Rota mesafesi (km) ",totalKM));

static List<DeliveryPoint> RoutePlanning(double warehouseLat,double warehouseLon, List<DeliveryPoint> deliveryPoints)
{
    List<DeliveryPoint> deliveryRoute = new List<DeliveryPoint>();
    List<DeliveryPoint> deliveryPointsNotVisited = new(deliveryPoints);

    var warehouse = new DeliveryPoint
    {
        Id = 0,
        Lat = warehouseLat,
        Lon = warehouseLon
    };
    deliveryRoute.Add(warehouse);
    while (deliveryPointsNotVisited.Any())
    {
        DeliveryPoint point = deliveryPointsNotVisited.OrderBy(x => Haversine.Distance(warehouse,x)).First();
        deliveryRoute.Add(point);
        deliveryPointsNotVisited.Remove(point);
        warehouse = point;
    }

    return deliveryRoute;
}

static List<DeliveryPoint> GetDeliveryPoints(string csvPath)
{
    var lines = File.ReadAllLines(csvPath);
    List<DeliveryPoint> deliveryPoints = new();
    foreach (var line in lines.Skip(1))
    {
        if(!int.TryParse(line.Split(',')[0], out int id))
            continue;
        if (!double.TryParse(line.Split(',')[1],NumberStyles.Float,CultureInfo.InvariantCulture, out double lat))
            continue;
        if (!double.TryParse(line.Split(',')[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            continue;

        deliveryPoints.Add(new DeliveryPoint
            {
                Id = id,
                Lat =lat,
                Lon =lon
            });
    }
    return deliveryPoints;
}

static double CalculateTotalTourDistance(List<DeliveryPoint> deliveryRoute)
{
    double totalDistance = 0;
    for (int i = 0; i < deliveryRoute.Count - 1; i++)
    {
        totalDistance += Haversine.Distance(deliveryRoute[i], deliveryRoute[i + 1]);
    }
    totalDistance += Haversine.Distance(deliveryRoute.Last(), deliveryRoute.First());
    return totalDistance;
}
