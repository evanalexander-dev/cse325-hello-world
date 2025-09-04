// See https://aka.ms/new-console-template for more information
var today = DateTime.Today;
var year = today.Year;

var nextChristmas = new DateTime(year, 12, 25);
if (today > nextChristmas) nextChristmas = new DateTime(year + 1, 12, 25);

var daysUntilChristmas = (nextChristmas - today).Days;

Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is {DateTime.Now}");
Console.WriteLine($"There {(daysUntilChristmas is > 1 or 0 ? "are" : "is")} {daysUntilChristmas} day{(daysUntilChristmas is > 1 or 0 ? "s" : string.Empty)} until the next Christmas.");