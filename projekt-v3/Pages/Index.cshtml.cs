using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace projekt_v3.Pages;

public class IndexModel : PageModel

{   
    //connecting input-fields to the C#-code
    [BindProperty] 
    public double Cups { get; set; }

    [BindProperty] 
    public double Deciliters { get; set; }

    [BindProperty]
    public double Ounces { get; set; }

    [BindProperty]
    public double Grams { get; set; }

    [BindProperty]
    public double Pounds { get; set; }

    [BindProperty]
    public double Kilograms { get; set; }

    [BindProperty]
    public double Miles { get; set; }

    [BindProperty]
    public double Kilometers { get; set; }

    [BindProperty]
    public double Feet { get; set; }

    [BindProperty]
    public double Centimeters { get; set; }
    

    

    //result variables
    public double? CupsResult { get; set; }
    public double? DecilitersResult { get; set; }
    public double? OuncesResult { get; set; }
    public double? GramsResult { get; set; }
    public double? PoundsResult { get; set; }
    public double? KilogramsResult { get; set; }
    public double? MilesResult { get; set; }
    public double? KilometersResult { get; set; }
    public double? FeetResult { get; set; }
    public double? CentimetersResult { get; set; }



    //convert units when pressing button
    public void OnPostCupsToDeciliters() 
    {
        DecilitersResult = UnitConverter.CupsToDeciliters(Cups);
    }

    public void OnPostDecilitersToCups()
    {

        CupsResult = UnitConverter.DecilitersToCups(Deciliters);
    }

    public void OnPostOuncesToGrams()
    {
        GramsResult = UnitConverter.OuncesToGrams(Ounces);
    } 

    public void OnPostGramsToOunces()
    {
        OuncesResult = UnitConverter.GramsToOunces(Grams);
    }

    public void OnPostPoundsToKilograms()
    {
        KilogramsResult = UnitConverter.PoundsToKilograms(Pounds);
    }

    public void OnPostKilogramsToPounds()
    {
        PoundsResult = UnitConverter.KilogramsToPounds(Kilograms);
    }

    public void OnPostMilesToKilometers()
    {
        KilometersResult = UnitConverter.MilesToKilometers(Miles);
    }

    public void OnPostKilometersToMiles()
    {
        MilesResult = UnitConverter.KilometersToMiles(Kilometers);
    }
    
    public void OnPostFeetToCentimeters()
    {
        CentimetersResult = UnitConverter.FeetToCentimeters(Feet);
    }

    public void OnPostCentimetersToFeet()
    {
        FeetResult = UnitConverter.CentimetersToFeet(Centimeters);
    }

}

