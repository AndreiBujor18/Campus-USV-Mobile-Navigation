using System;

public static class GeoUtils
{
    private const double R_EARTH_M = 6371000.0;
    private const double Deg2Rad = Math.PI / 180.0;
    private const double Rad2Deg = 180.0 / Math.PI;

    // Bearing în grade [0..360)
    public static float Bearing(double lat1, double lon1, double lat2, double lon2)
    {
        double φ1 = lat1 * Deg2Rad;
        double φ2 = lat2 * Deg2Rad;
        double Δλ = (lon2 - lon1) * Deg2Rad;

        double y = Math.Sin(Δλ) * Math.Cos(φ2);
        double x = Math.Cos(φ1) * Math.Sin(φ2) -
                   Math.Sin(φ1) * Math.Cos(φ2) * Math.Cos(Δλ);

        double θ = Math.Atan2(y, x) * Rad2Deg;
        return (float)((θ + 360.0) % 360.0);
    }

    // Distanța Haversine în metri
    public static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
    {
        double φ1 = lat1 * Deg2Rad;
        double φ2 = lat2 * Deg2Rad;
        double Δφ = (lat2 - lat1) * Deg2Rad;
        double Δλ = (lon2 - lon1) * Deg2Rad;

        double sin_dφ = Math.Sin(Δφ / 2.0);
        double sin_dλ = Math.Sin(Δλ / 2.0);

        double a = sin_dφ * sin_dφ +
                   Math.Cos(φ1) * Math.Cos(φ2) * sin_dλ * sin_dλ;

        double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));
        return R_EARTH_M * c;
    }
}
