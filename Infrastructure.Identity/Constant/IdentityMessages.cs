namespace Infrastructure.Identity.Constant;

public static class IdentityMessages
{
    // مشترک بین همه‌ی سرویس‌ها
    public static class Common
    {
        public const string Canceled = "عملیات لغو شد.";
        public const string Unexpected = "خطای پیش‌بینی‌نشده رخ داد.";
    }

    public static class Role
    {
        public const string NotFound = "نقش مورد نظر پیدا نشد.";
        public const string CannotRename = "نقش‌های سیستمی قابل تغییر نام نیستند.";
        public const string CannotDelete = "نقش‌های سیستمی قابل حذف نیستند.";
        public const string InUse = "نقشی که به کاربران اختصاص داده شده قابل حذف نیست.";
    }

    public static class User
    {
        public const string NotFound = "کاربر مورد نظر پیدا نشد.";
        public const string CannotDeleteLastAdmin = "آخرین مدیر سیستم قابل حذف نیست.";
        public const string CannotRemoveLastAdmin = "نقش مدیر را نمی‌توان از آخرین مدیر سیستم گرفت.";
    }

    public static class Auth
    {
        public const string InvalidCredentials = "نام کاربری یا رمز عبور صحیح نیست.";
        public const string EmailNotConfirmed = "ایمیل شما هنوز تأیید نشده است.";
        public const string LockedOut = "حساب شما به‌دلیل تلاش‌های ناموفق موقتاً قفل شده است. بعداً دوباره تلاش کنید.";
        public const string Blocked = "حساب کاربری شما مسدود شده است.";
        public const string InvalidRefreshToken = "نشست شما معتبر نیست. دوباره وارد شوید.";
        public const string InvalidConfirmationLink = "لینک تأیید ایمیل معتبر نیست یا منقضی شده است.";
        public const string EmailSendFailed = "ثبت‌نام انجام شد، اما ارسال ایمیل تأیید ناموفق بود. بعداً دوباره تلاش کنید.";
        public const string NotAuthenticated = "کاربر وارد سیستم نشده است.";
    }
}