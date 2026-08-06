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
}
