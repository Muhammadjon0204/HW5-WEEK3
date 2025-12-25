

using TASK1;

Student student=new Student("Muhammad","Sirk, dom 10");
student.AddCourceGrade("Matematika",85);
student.AddCourceGrade("English",90);
student.AddCourceGrade("C++/C#",75);

System.Console.WriteLine(student.ToString());
System.Console.Write("=====Grades=====");
System.Console.WriteLine();
student.PrintGrades();
System.Console.Write($" Average : {student.getAverageGrade()}");
System.Console.WriteLine();


Teacher teacher=new Teacher("Sara","Autovokzal");
System.Console.WriteLine($"{teacher.ToString()}");
teacher.addCource("Matematika");
teacher.addCource("Chemistry");
teacher.removeCources("Physics");
teacher.GetInfoCources();