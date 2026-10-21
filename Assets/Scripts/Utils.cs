using UnityEngine;

public static class Utils
{
    public const string BEDROOM_SCENE = "BedroomScene";
    public const string MINIGAME_SCENE = "MinigameScene";

    public enum Time
    {
        Day,
        Night,
    }

    public enum Weekday
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday,
    }

    public static string GetWeekdayName(Weekday day)
    {
        if (day == Weekday.Monday)
            return "Monday";
        if (day == Weekday.Tuesday)
            return "Tuesday";
        if (day == Weekday.Wednesday)
            return "Wednesday";
        if (day == Weekday.Thursday)
            return "Thursday";
        if (day == Weekday.Friday)
            return "Friday";
        if (day == Weekday.Saturday)
            return "Saturday";
        if (day == Weekday.Sunday)
            return "Sunday";
        return "";
    }

    public static Weekday GetNextDay(Weekday day)
    {
        return (Weekday)(((int)day + 1) % 7);
    }

    public static string PERSONALITY_INNOCENCE = "Innocence";
    public static string PERSONALITY_SOCIABILITY = "Sociability";
    public static string PERSONALITY_DILIGENCE = "Diligence";
    public static string PERSONALITY_CHARM = "Charm";
    public static string PERSONALITY_GENTLENESS = "Gentleness";

    public static string SKILL_BOOKSMART = "Booksmart";
    public static string SKILL_FITNESS = "Fitness";
    public static string SKILL_TECH = "Tech";
    public static string SKILL_MUSICALITY = "Musicality";
    public static string SKILL_ARTISTRY = "Artistry";

    public static string ADAM_POINTS = "adam_points";
    public static string BELLAMY_POINTS = "bellamy_points";
    public static string JESSE_POINTS = "jesse_points";
    public static string ROBIN_POINTS = "robin_points";
    public static string YUE_POINTS = "yue_points";

    public static class Locations
    {
        public const string BATHROOM = "Bathroom";
        public const string BEDROOM = "Bedroom";
        public const string GYM = "Gym";
        public const string KITCHEN = "Kitchen";
        public const string PARK = "Park";
        public const string PUB = "Pub";
        public const string STREET = "Street";
    }

    public static class Animations
    {
        public const string CROSSFADE_IN = "Crossfade_In";
        public const string CROSSFADE_OUT = "Crossfade_Out";
        public const string ENABLE = "Enable";
        public const string FADE_IN = "Fade In";
        public const string FADE_OUT = "Fade Out";
        public const string HIDE = "Hide";
        public const string INCREASE = "Increase";
        public const string MAP = "Map";
        public const string OPEN = "Open";
    }

    public static class Songs
    {
        public const string CONCERT = "concert";
        public const string CONVERSATION = "conversation";
        public const string DEFAULT = "default";
        public const string FINAL = "final";
        public const string LAST_DAY = "last_day";
        public const string MINIGAME = "minigame";
    }

    public static class Tags
    {
        public const string CLOSE_TO_PHONE = "close_to_phone";
    }

    public enum MapSource
    {
        Main,
        Phone,
    }
}
