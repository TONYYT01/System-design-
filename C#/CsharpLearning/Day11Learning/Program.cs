// class Employee
// {
//     public string Name {get;set;}="";
//     public Employee(string name)
//     {
//         Name=name;
//     }
// }
// class Developer:Employee
// {
//     public int id {get;set;}

//     public Developer(string name,int id) :base(name)
//     {
//         this.id=id;
//     }

//     public void Data()
//     {
//         Console.WriteLine($"ID : {id}");
//         Console.WriteLine($"Name : {Name}");
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         Developer dev=new Developer("Naveen",1);
//         dev.Data();
//     }
// }



class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is Work");
    }
}
class Developer : Employee
{
    public override void Work()
    {
        Console.WriteLine("Developer work");
    }
}
class Tester : Developer
{
    public override void Work()
    {
        Console.WriteLine("tester is in work");
    }
}

class Program
{
    static void Main()
    {
        Developer dev=new Developer();
        Tester test=new Tester();
        Employee emp=new Employee();

        dev.Work();
        test.Work();
        emp.Work();
    }
}