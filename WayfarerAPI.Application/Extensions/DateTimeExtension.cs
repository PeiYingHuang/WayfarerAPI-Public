namespace WayfarerAPI.Application.Extensions
{
    public static class DateTimeFormats
    {
        public const string DateOnly = "yyyy-MM-dd";          // API 用：純日期
        public const string Iso = "yyyy-MM-ddTHH:mm:ss";      // API 用：日期+時間
        public const string Display = "yyyy-MM-dd HH:mm";     // 僅供後端自己產生「給人看」文字時用，不進 DTO
    }
    public static class DateTimeExtension
    {
        // 給 Response DTO 用
        public static string? ToApiDate(this DateTime? value)
            => value?.ToString(DateTimeFormats.DateOnly);

        public static string? ToApiDateTime(this DateTime? value)
            => value?.ToString(DateTimeFormats.Iso);

        // 給後端自己要產生「人看的文字」時用（例如 Email、LINE 通知內容），不要拿來填 DTO
        public static string? ToDisplayDateTime(this DateTime? value)
            => value?.ToString(DateTimeFormats.Display);
    }
}
