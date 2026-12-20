using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TradeR.Services.Interfaces
{
    public interface IStrategiesRepository
    {
        Task<IReadOnlyList<string>> GetNamesAsync(CancellationToken cancellationToken);
    }
}
