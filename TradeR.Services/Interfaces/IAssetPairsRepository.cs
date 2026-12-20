using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Models.Market;

namespace TradeR.Services.Interfaces
{
    public interface IAssetPairsRepository
    {
        Task<IReadOnlySet<string>> GetMissingAssetPairsAsync(
            IEnumerable<string> assetPairs,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<AssetPairTimeRange>> GetTimeRangesAsync(
            IEnumerable<AssetPairInterval> assetPairs,
            CancellationToken cancellationToken);
    }
}
