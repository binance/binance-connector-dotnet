//
// Binance .NET Connector
// https://github.com/binance/binance-connector-dotnet
//
// Distributed under the MIT License. See the LICENCE file.
// Documentation: https://binance.github.io/binance-connector-dotnet/
//

using System.Text.Json;
using System.Text.Json.Serialization;
using Binance.Common;

namespace Binance.MarginTrading.RestApi;

public sealed class QueryCrossIsolatedMarginCapitalFlowV2ResponseRowsInner
{
    /// <summary>id.</summary>
    [JsonPropertyName("id")]
    public long? Id { get; set; }

    /// <summary>tran Id.</summary>
    [JsonPropertyName("tranId")]
    public long? TranId { get; set; }

    /// <summary>timestamp.</summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }

    /// <summary>asset.</summary>
    [JsonPropertyName("asset")]
    public string? Asset { get; set; }

    /// <summary>Trading pair. Only returned for isolated margin.</summary>
    [JsonPropertyName("symbol")]
    public string? Symbol { get; set; }

    /// <summary>type.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>amount.</summary>
    [JsonPropertyName("amount")]
    public string? Amount { get; set; }

    /// <summary>Note. Only returned when applicable; absent otherwise.</summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }
}
