using System;

namespace TASK1;

public class Teacher : Person
{
private const int _maxCource=5;
private int _numCources=0;
private List<string> cources=new List<string>();
public Teacher(){}
public Teacher(string name,string address):base(name,address){}
    public override string ToString()
    {
        return $"Teacher {_name} live in {_address}";
    }
 public bool addCource(string cource)
    {
        if (_numCources >= _maxCource)
        {
            System.Console.WriteLine("Limit has been ended of adding cources");
            return false;
        }
        if (cources.Contains(cource))
        {
            return false;
        }
        cources.Add(cource);
        _numCources++;
        return true;
    }    

public bool removeCources(string cource)
    {
        if (!cources.Contains(cource))
        {
            return false;
        }
        cources.Remove(cource);
        _numCources--;
        return true;
    }    

public void GetInfoCources()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("=======Teacher's added Cource========");
        System.Console.WriteLine();
        foreach (var cource in cources)
        {
            System.Console.WriteLine($"Teacher added the {cource} cource");
        }
    }

}
