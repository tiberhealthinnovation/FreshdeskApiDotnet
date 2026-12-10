using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FreshdeskApi.Client.Pagination;

namespace FreshdeskApi.Client;

public interface IFreshdeskHttpClient
{
    public long RateLimitRemaining { get; }

    public long RateLimitTotal { get; }

    public Task<T> ApiOperationAsync<T>(HttpMethod method, string url, CancellationToken cancellationToken = default)
        where T : new();

    public Task<T> ApiOperationAsync<T, TBody>(HttpMethod method, string url, TBody? body, CancellationToken cancellationToken = default)
        where T : new()
        where TBody : class;

    public IAsyncEnumerable<T> GetPagedResults<T>(
        string initialUrl,
        IPaginationConfiguration pagingConfiguration,
        CancellationToken cancellationToken = default);
}
