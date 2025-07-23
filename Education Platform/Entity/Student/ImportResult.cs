namespace Education_Platform.Entity.Student;

public class ImportResult
{
    public int SuccessCount { get; set; }  // عدد السجلات المستوردة بنجاح
    public List<string> Errors { get; set; } = new List<string>();  // قائمة بأخطاء الاستيراد
}