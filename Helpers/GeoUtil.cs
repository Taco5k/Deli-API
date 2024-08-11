namespace Deli.Helpers;

using System;
using System.Collections.Generic;

public class GeoPoint
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class GeoUtil
{
    public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // Radius of the Earth in kilometers
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c; // Distance in kilometers
    }

    private static double ToRadians(double angle)
    {
        return angle * (Math.PI / 180);
    }

    public static GeoPoint FindClosestPoint(GeoPoint target, List<GeoPoint> points)
    {
        GeoPoint closestPoint = null;
        double minDistance = double.MaxValue;

        foreach (var point in points)
        {
            double distance = CalculateDistance(target.Latitude, target.Longitude, point.Latitude, point.Longitude);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestPoint = point;
            }
        }

        return closestPoint;
    }
}