using System.ComponentModel.DataAnnotations;

namespace BeinHaZmanimFinderAPI.Models;


public class ActivityPlace
{
    [Required(ErrorMessage = "This is required")]
    public int Id { get; set; } 


    [Required(ErrorMessage = "This is required")]
    [StringLength(70, ErrorMessage = "This is can be max 70 chars")]
    public string Name { get; set; } = string.Empty;


    [Required(ErrorMessage = "This is required")]
    [StringLength(35, ErrorMessage = "This is can be max 35 chars")]
    [RegularExpression("^Restaurant|Water Park|Nature Trail|Museum|Historical Site|Adventure|Park|Boat Trip|Visitor|Center|Children Activity$")]
    public string Category { get; set; } = string.Empty;


    [Required(ErrorMessage = "This is required")]
    [StringLength(40, ErrorMessage = "This is can be max 40 chars")]
    public string City { get; set; } = string.Empty;


    [Required(ErrorMessage = "This is required")]
    [StringLength(50, ErrorMessage = "This is can be max 50 chars")]
    public string Area { get; set; } = string.Empty;


    [Required(ErrorMessage = "This is required")]
    [StringLength(30, ErrorMessage = "This is can be max 30 chars")]
    [RegularExpression("^Families|Children|Youth|Adults|Men|Women$")]
    public string TargetAudience { get; set; } = string.Empty;


    [Required(ErrorMessage = "This is required")]
    [Range(0, 1000, ErrorMessage = "The price can be between 0 - 1,000")]
    public decimal PricePerPerson { get; set; }


    [Required(ErrorMessage = "This is required")]
    [Range(0, 18, ErrorMessage = "The price can be between 0 - 18")]
    public int MinimumAge { get; set; }


    [Required(ErrorMessage = "This is required")]
    public DateTime AvailableDate { get; set; }


    [Required(ErrorMessage = "This is required")]
    public bool IsAccessible { get; set; } = false;

    [Required(ErrorMessage = "This is required")]
    public bool RequiresKashrut { get; set; } = false;

    [StringLength(50, ErrorMessage = "This is can be max 50 chars")]
    public string? KashrutAuthority { get; set; }
}