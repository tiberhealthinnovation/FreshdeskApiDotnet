namespace FreshdeskApi.Client.Pagination;

public interface IPageBasedPaginationConfiguration : IPaginationConfiguration
{
    public int StartingPage { get; }

    public int? PageSize { get; }
}
