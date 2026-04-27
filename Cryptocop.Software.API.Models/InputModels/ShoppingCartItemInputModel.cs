using System.ComponentModel.DataAnnotations;

namespace Cryptocop.Software.API.Models.InputModels;

public class ShoppingCartItemInputModel
{
  [Required]
  public string ProductIdentifier { get; set; } = null!;

  [Required]
  [Range(0.01f, float.MaxValue, ErrorMessage = "Quantity must be 0.01 or greater")]
  public float? Quantity { get; set; }
}