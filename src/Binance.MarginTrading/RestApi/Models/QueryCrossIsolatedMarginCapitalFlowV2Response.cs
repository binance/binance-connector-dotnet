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

public sealed class QueryCrossIsolatedMarginCapitalFlowV2Response
{
    [JsonPropertyName("rows")]
    public List<QueryCrossIsolatedMarginCapitalFlowV2ResponseRowsInner>? Rows { get; set; }

    /// <summary>
    /// The id to pass as fromId to fetch the next page. It is returned when the number of rows in this page
    /// equals limit, i.e. the page is full. It is not returned when the page has fewer rows than limit. -
    /// Not returned: there is no more data. Stop paging. - Returned: there may be more data. Request the
    /// next page with fromId set to this value. If the page happened to be the last one and was exactly
    /// full, the next request returns an empty rows array; treat that as the end.
    /// </summary>
    [JsonPropertyName("nextFromId")]
    public long? NextFromId { get; set; }
}
