using HR_BlazorApp.Models.Common;

namespace HR_BlazorApp.Extensions;

public static class GenderExtensions
{
    //public static string ToDisplay(this Gender gender) => gender switch
    //{
    //    Gender.Male => "مرد",
    //    Gender.Female => "زن",
    //    _ => gender.ToString()
    //};
    public static string ToDisplay(this Gender gender)
    {
        if (gender == Gender.Male)
            return "مرد";

        if (gender == Gender.Female)
            return "زن";

        return gender.ToString();
    }
}