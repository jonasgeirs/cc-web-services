using Newtonsoft.Json;

namespace Cryptocop.Software.API.Models.Dtos;

public class CryptoCurrencyDto
{
  public string Id { get; set; } = null!;
  public string Symbol { get; set; } = null!;
  public string Name { get; set; } = null!;
  public string Slug { get; set; } = null!;

  [JsonProperty("price_usd")]
  public float PriceInUsd { get; set; }

  [JsonProperty("tagline")]
  public string ProjectDetails { get; set; } = null!;
}