using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLibrary.Models;

public class Location
{
    public int LocationID { get; set; }
    
    [Required]
    [Column(TypeName = "varchar(100)")]
    public string Name { get; set; }
    
    [Required]
    [Column(TypeName = "varchar(100)")]
    public string City { get; set; }
    
    [Required]
    [Column(TypeName = "varchar(2)")]
    public string State { get; set; }
    
    public List<Product> Products { get; set; } = new List<Product>();
}