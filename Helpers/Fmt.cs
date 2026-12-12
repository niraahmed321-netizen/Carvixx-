using System;

namespace Carvixx.Helpers
{
    // Small formatting helpers shared by every screen.
    public static class Fmt
    {
        public static string Money(double value)
        {
            return "EGP " + value.ToString("N2");
        }

        public static string TimeText(int minutes)
        {
            if (minutes <= 0) return "0 min";
            if (minutes < 60) return minutes + " min";

            int hours = minutes / 60;
            int rest = minutes % 60;

            return rest == 0 ? hours + " h" : hours + " h " + rest + " min";
        }

        public static string ShortDate(DateTime date)
        {
            return date.ToString("dd MMM yyyy");
        }

        public static string ShortDateTime(DateTime date)
        {
            return date.ToString("dd MMM yyyy, HH:mm");
        }

        public static string Cut(string? text, int max)
        {
            text = text ?? "";
            if (text.Length <= max) return text;
            return text.Substring(0, Math.Max(0, max - 3)) + "...";
        }
    }
}
