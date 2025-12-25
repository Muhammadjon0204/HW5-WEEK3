using System;

namespace TASK1;

public class Student : Person
{

    private const int _maxCources = 30;
    private int _numCources = 0;
    private List<string> cources = new List<string>();
    private List<int> grades = new List<int>();

    public Student() { }

    public Student(string name, string addres) : base(name, addres) { }

    public override string ToString()
    {
        return $"Student {_name} live in {_address}";
    }

    public void AddCourceGrade(string cource, int grade)
    {

        if (_numCources >= _maxCources)
        {
            System.Console.WriteLine("Limit of add cources has been ended!!");
            return;
        }
        if (cources.Contains(cource))
        {
            System.Console.WriteLine("Cources was added sucesfully !!");
        }
        cources.Add(cource);
        grades.Add(grade);
        _numCources++;

    }

    public void PrintGrades()
    {
        for (int i = 0; i < _numCources; i++)
        {
            System.Console.WriteLine($" {cources[i]} - {grades[i]} ");
        }
    }

    public double getAverageGrade()
    {
        if (_numCources == 0) return 0.0;

        int sum = 0, cnt = 0;
        for (int i = 0; i < _numCources; i++)
        {
            sum += grades[i];
            cnt++;
        }
        return sum / cnt;
    }

}
