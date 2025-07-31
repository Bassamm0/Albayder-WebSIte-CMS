using TimeZoneConverter;

namespace AlbayaderWeb
{
    public static class UtilityHelper
    {

        public static DateTime convertUTCtoTimeZone(DateTime timeUtc, string timezone)
        {
            try
            {
                string windowsTimeZoneId = TZConvert.IanaToWindows(timezone);
                TimeZoneInfo targetZone = TimeZoneInfo.FindSystemTimeZoneById(windowsTimeZoneId);
                return TimeZoneInfo.ConvertTimeFromUtc(timeUtc, targetZone);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Timezone conversion failed: {e.Message}");
                return timeUtc; // fallback to original
            }
        }



    }
}
