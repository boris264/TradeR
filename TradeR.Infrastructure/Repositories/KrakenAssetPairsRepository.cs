using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Infrastructure.Models.Dtos;
using TradeR.Infrastructure.Repositories.Interfaces;
using TradeR.Services.Interfaces;
using TradeR.Services.Models.Market;

namespace TradeR.Infrastructure.Repositories
{
    internal class KrakenAssetPairsRepository : IAssetPairsRepository
    {
        private readonly IKrakenOhlcvtRepository krakenOhlcvtRepository;

        public KrakenAssetPairsRepository(IKrakenOhlcvtRepository krakenOhlcvtRepository)
        {
            this.krakenOhlcvtRepository = krakenOhlcvtRepository;
        }

        public async Task<IReadOnlySet<string>> GetMissingAssetPairsAsync(
            IEnumerable<string> assetPairs,
            CancellationToken cancellationToken)
        {
            return await krakenOhlcvtRepository.GetAssetPairsThatDontExist(assetPairs, cancellationToken);
        }

        public async Task<IReadOnlyList<AssetPairTimeRange>> GetTimeRangesAsync(
            IEnumerable<AssetPairInterval> assetPairs,
            CancellationToken cancellationToken)
        {
            var timeRanges = await krakenOhlcvtRepository.GetTimeRangesForAssetPairs(
                assetPairs.Select(x => new KrakenAssetPairInterval
                {
                    AssetPair = x.AssetPair,
                    IntervalMinutes = (int)x.Interval
                }),
                cancellationToken);

            return timeRanges
                .Select(x => new AssetPairTimeRange(
                    x.AssetPair,
                    x.IntervalMinutes,
                    DateTimeOffset.FromUnixTimeSeconds(x.OldestTime).UtcDateTime,
                    DateTimeOffset.FromUnixTimeSeconds(x.NewestTime).UtcDateTime))
                .ToList();
        }
    }
}
