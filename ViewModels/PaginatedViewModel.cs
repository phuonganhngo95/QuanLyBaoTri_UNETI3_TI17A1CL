namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public sealed class PaginatedViewModel<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int CurrentPage { get; init; }
    public int PageSize { get; init; } = 6;
    public int TotalRecords { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalRecords / (double)PageSize);
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}
