namespace HR_BlazorApp.Models.HR.Qualifications.Education
{
    public class EducationDetailsModel
    {
        public Guid Id { get; set; }    
        public string Institute { get; set; } = null!;
        public string FieldOfStudy { get; set; } = null!;

    }
}
