namespace PersonalFinance.Shared.DTOs.Watchlist;

public class SaveArticleResponseDto
{
    public bool Success { get; set; }
    public bool AlreadySaved { get; set; }
    public int Id { get; set; }
}
