namespace ApplicantsApi.Models.Requests
{
    public class CreateApplicantRequest
    {
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }
        public string? State { get; set; }
    }
}
