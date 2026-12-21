using System;
using System.Collections.Generic;

namespace TradeR.SharedKernel.Pagination
{
    public sealed class PagedList<T>
    {
        public PagedList(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
            ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

            Items = items;
            Page = page;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        public IReadOnlyList<T> Items { get; }

        public int Page { get; }

        public int PageSize { get; }

        public int TotalCount { get; }

        public int TotalPages => (int)((TotalCount + (long)PageSize - 1) / PageSize);
    }
}
