namespace FreshdeskApi.Client.Pagination;

public interface ITokenBasedPaginationConfiguration : IPaginationConfiguration
{
    public string? StartingToken { get; }

    public int? PageSize { get; }
}
