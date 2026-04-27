using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Cryptocop.Software.API.Models.Dtos;

public class ExchangeDto
{
  [JsonProperty("id")]
  public string Id { get; set; } = null!;

  [JsonProperty("name")]
  public string Name { get; set; } = null!;

  [JsonProperty("slug")]
  public string Slug { get; set; } = null!;

  [JsonProperty("base_asset_symbol")]
  public string AssetSymbol { get; set; } = null!;

  [JsonProperty("price_usd")]
  public float? PriceInUsd { get; set; }

  [JsonProperty("last_trade_at")]
  public DateTime? LastTrade { get; set; }
}