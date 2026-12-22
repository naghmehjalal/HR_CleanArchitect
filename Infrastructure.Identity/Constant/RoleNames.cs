namespace Infrastructure.Identity.Constant;
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static readonly string[] Protected = [Admin, User];
}
