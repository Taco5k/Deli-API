namespace Deli.DATA.DTOs
{

    public class QuestionsDto: BaseDto<Guid>
    {
        public string? Question { get; set; }
        public string? Answer { get; set; } 
        
    }
}
