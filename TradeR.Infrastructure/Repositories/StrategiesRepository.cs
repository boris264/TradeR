using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Interfaces;
using TradeR.Services.Strategies.Interfaces;

namespace TradeR.Infrastructure.Repositories
{
    internal class StrategiesRepository : IStrategiesRepository
    {
        private readonly IEnumerable<IStrategy> strategies;

        public StrategiesRepository(IEnumerable<IStrategy> strategies)
        {
            this.strategies = strategies;
        }

        public Task<IReadOnlyList<string>> GetNamesAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<string>>(strategies.Select(x => x.Name).ToList());
        }
    }
}
