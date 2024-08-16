namespace Deli.DATA.DTOs
{

    public class QuestionsDto : BaseDto<Guid>
    {
        public string? Question { get; set; }
        public string? EnQuestion { get; set; }
        public string? ArQuestion { get; set; }
        public string? Answer { get; set; }
        public string? EnAnswer { get; set; }
        public string? ArAnswer { get; set; }
    }
}
