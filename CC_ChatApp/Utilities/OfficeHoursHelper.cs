namespace CC_ChatApp.Utilities
{
    public class OfficeHoursHelper
    {
        public static bool IsDuringOfficeHours()
        {
            var now = DateTime.UtcNow;
            var day = now.DayOfWeek;
            var time = now.TimeOfDay;

            // Assuming office hours are Mon-Fri 9:00-17:00 UTC
            return day >= DayOfWeek.Monday && day <= DayOfWeek.Friday &&
                   time >= new TimeSpan(9, 0, 0) && time < new TimeSpan(17, 0, 0);
        }
    }
}
