namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public sealed class PaginationViewModel
{
    public int CurrentPage { get; init; }
    public int PageSize { get; init; } = 6;
    public int TotalRecords { get; init; }
    public int TotalPages { get; init; }
    public string Action { get; init; } = "Index";
    public string Controller { get; init; } = "";
    public string? Sort { get; init; }
    public string? Status { get; init; }
}