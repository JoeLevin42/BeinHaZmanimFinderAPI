using System.ComponentModel.DataAnnotations;
    
 namespace BeinHaZmanimFinderAPI.Models;

public class Accommodation
{
    [Required(ErrorMessage = "This is required")]
    public int Id { get; set; }


    [Required(ErrorMessage = "This is required")]
    [StringLength(70, ErrorMessage = "This is can be max 70 chars")]
    public string Name { get; set; } = string.Empty;



    [Required(ErrorMessage = "This is required")]
    [StringLength(30, ErrorMessage = "This is can be max 30 chars")]
    [RegularExpression("^Hotel|Vacation|$Apartment|Guest House|Zimmer|Resort|Hostel")]
    public string AccommodationType { get; set; } = string.Empty;



    [Required(ErrorMessage = "This is required")]
    [StringLength(40, ErrorMessage = "This is can be max 40 chars")]
    public string City { get; set; } = string.Empty;



    [Required(ErrorMessage = "This is required")]
    [StringLength(50, ErrorMessage = "This is can be max 50 chars")]
    public string Area { get; set; } = string.Empty;



    [Required(ErrorMessage = "This is required")]
    [StringLength(50, ErrorMessage = "This is can be max 50 chars")]
    [RegularExpression("^Eida Charedit|Rav Rubin|Rav Landau|Badatz Mehadrin|Local Kehillah$")]
    public string KashrutAuthority { get; set; } = string.Empty;



    [Required(ErrorMessage = "This is required")]
    [Range(0,10000, ErrorMessage = "The price can be between 0 - 10,000")]
    public decimal PricePerNight { get; set; }


    [Required(ErrorMessage = "This is required")]
    [Range(0, 500, ErrorMessage = "The price can be between 0 - 500")]
    public int MaximumGuests { get; set; }



    [Required(ErrorMessage = "This is required")]
    public DateTime AvailableFrom { get; set; }



    [Required(ErrorMessage = "This is required")]
    public bool IsAccessible { get; set; } = false;



    [Required(ErrorMessage = "This is required")]
    public bool IsAbroad { get; set; } = false;

}