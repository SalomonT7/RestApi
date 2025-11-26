namespace ApplicantsApi.Models.Requests
{
    public class UpdateEmailRequest
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
    }
}
