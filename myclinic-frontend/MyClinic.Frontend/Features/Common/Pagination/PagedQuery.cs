namespace MyClinic.Frontend.Features.Common.Pagination;

public sealed class PagedQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalCount { get; private set; }
    
    public int TotalPages => PageSize <= 0 
        ? 0 
        : (int)Math.Ceiling((double)TotalCount / PageSize);
    
    public void SetTotal(int total) => TotalCount = total;
    public void Reset() => Page = 1;
}