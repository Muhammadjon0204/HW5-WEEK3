using System;

namespace TASKS;

public class BirdCount
{

public int[] _birdsPerDay;

public BirdCount(){}
public BirdCount(int[] birdsPerDay)
    {
        _birdsPerDay=birdsPerDay;
    }
public static int[] LastWeek()
    {
        return new int[] {0, 2, 5, 3, 7, 8, 4 };
    }    

public int Today()
    {
        return _birdsPerDay[_birdsPerDay.Count()-1];
    }    

public int IncrementTodaysCount()
    {
        return ++_birdsPerDay[_birdsPerDay.Count()-1];
    }

public bool HasDayWithoutBirds()
    {
        return Array.Exists(_birdsPerDay,y=>y==0);
    }

public int CountForFirstDays(int numDays)
    {
        int sum=0;
        for (int i = 0; i < numDays; i++)
        {
            sum+=_birdsPerDay[i];
        }
        return sum;
    }

public int BusyDays()
    {
        int busy=0;
        foreach (var item in _birdsPerDay)
        {
            if (item >= 5)
            {
                busy++;
            }
        }
        return busy;
    }    

}
