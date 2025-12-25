
using TASKS;

System.Console.WriteLine("=====In the Last Week=====");
int[] LastWeekCount = BirdCount.LastWeek();

for (int i = 0; i < LastWeekCount.Count(); i++)
{
    System.Console.Write($"{LastWeekCount[i]}");
    if (i < LastWeekCount.Count()-1)
    {
        System.Console.Write(", ");
    }
}

System.Console.WriteLine();
int[] birdsPerDay = {  2, 5, 0, 7, 4, 1 };
var birdCount = new BirdCount(birdsPerDay);
System.Console.WriteLine("===============This Week===============");
for (int i = 0; i < birdsPerDay.Count() - 1; i++)
{

    System.Console.Write($"{birdsPerDay[i]} , ");

}
System.Console.Write($"{birdsPerDay[birdsPerDay.Count() - 1]}");
System.Console.WriteLine();
System.Console.WriteLine();
System.Console.WriteLine($"Count birds today : {birdCount.Today()}");

System.Console.WriteLine($"Increment todays count : {birdCount.IncrementTodaysCount()}");

System.Console.WriteLine($"Did we have free day to count ? - {birdCount.HasDayWithoutBirds()}");
int n = 4;
System.Console.WriteLine($"Sum of count of first {n} day is : {birdCount.CountForFirstDays(n)} ");

System.Console.WriteLine($"Count of very busy day is : {birdCount.BusyDays()}");