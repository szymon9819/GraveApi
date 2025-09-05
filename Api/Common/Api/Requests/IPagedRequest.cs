namespace Api.Common.Api.Requests;

public interface IPagedRequest
{
    const int MaxPageSize = 100;
    int Page { get; }
    int PageSize { get; }
}
