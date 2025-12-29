public static class UnitConverter
{
    public static double CupsToDeciliters(double cups)
    {
        return cups * 2.365882;
    }

    public static double DecilitersToCups(double deciliters)
    {
        return deciliters / 2.365882;
    }

    public static double OuncesToGrams(double ounces)
    {
        return ounces * 28.34952;
    }

    public static double GramsToOunces(double grams)
    {
        return grams / 28.34952;
    }

    public static double PoundsToKilograms(double pounds)
    {
        return pounds * 0.453592;
    }

    public static double KilogramsToPounds(double kilograms)
    {
        return kilograms / 0.453592;
    }

    public static double MilesToKilometers(double miles)
    {
        return miles * 1.609344;
    }

    public static double KilometersToMiles(double kilometers)
    {
        return kilometers / 1.609344;
    }

    public static double FeetToCentimeters(double feet)
    {
        return feet * 30.48;
    }

    public static double CentimetersToFeet(double centimeters)
    {
        return centimeters / 30.48;
    }
}