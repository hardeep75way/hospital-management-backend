namespace Hospital_Management.Application.DTOs;

public class ExcelUploadResultDto
{
    public int TotalRows { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
}
