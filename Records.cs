using System;
namespace consoleapp1
{
    public enum DayType
{
    Weekday,
    Weekend
}
public record Book(string title, string author, double price);

}