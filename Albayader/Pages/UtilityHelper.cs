using TimeZoneConverter;

namespace AlbayaderWeb
{
    public static class UtilityHelper
    {
    
        public static DateTime convertUTCtoTimeZone(DateTime timeUtc, string timezone)
        {

            string windowsTimeZoneId = TZConvert.IanaToWindows(timezone);
            DateTime cstTime= new DateTime(); 

            //if (timezone == "Asia/Dubai")
            //{
            //    timezone = "Arabian Standard Time";
            //}
           
            try
            {
                TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById(windowsTimeZoneId);
                 cstTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone);
            }
            catch (Exception e)
            {

            }
            
           
    
                          
            return cstTime;
        }


    }
}
