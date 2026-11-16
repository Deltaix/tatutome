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

    public static string PERSONALITY_INNOCENCE = "innocence";
    public static string PERSONALITY_SOCIABILITY = "sociability";
    public static string PERSONALITY_DILIGENCE = "diligence";
    public static string PERSONALITY_CHARM = "charm";
    public static string PERSONALITY_GENTLENESS = "gentleness";

    public static string SKILL_BOOKSMART = "booksmart";
    public static string SKILL_FITNESS = "fitness";
    public static string SKILL_TECH = "tech";
    public static string SKILL_MUSICALITY = "musicality";
    public static string SKILL_ARTISTRY = "artistry";

    public static string ADAM_POINTS = "adam_points";
    public static string BELLAMY_POINTS = "bellamy_points";
    public static string JESSE_POINTS = "jesse_points";
    public static string ROBIN_POINTS = "robin_points";
    public static string YUE_POINTS = "yue_points";

    public static class Locations
    {
        public const string BATHROOM = "bathroom";
        public const string BEDROOM = "bedroom";
        public const string GYM = "gym";
        public const string KITCHEN = "kitchen";
        public const string PARK = "park";
        public const string PUB = "pub";
        public const string STREET = "street";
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

    public static class Flags
    {
        public const string MET_ADAM = "met_adam";
        public const string MET_BELLAMY = "met_bellamy";
        public const string TUTORIAL_READ = "tutorial_read";
    }

    public enum MapSource
    {
        Main,
        Phone,
    }

    public static string FirstCharacterToUpper(string anyString)
    {
        return anyString[0].ToString().ToUpper() + anyString.Substring(1);
    }
}
