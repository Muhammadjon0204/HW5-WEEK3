using System;

namespace TASK1;

public class Person
{

protected string _name;
protected string _address;

public Person(){}

public Person(string name,string addres)
    {
        _name=name;
        _address=addres;
    }

public string GetName()
    {
        return _name;
    }    
public string GetAddress()
    {
        return _address;
    }    
public void SetAddress(string address)
    {
        _address=address;
    }

    public override string ToString()
    {
        return $"{_name} live in {_address}";
    }

}
