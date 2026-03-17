using System;

// 1. Əsas Sinif (Base Class)
public class Person
{
    public string FirstName;
    public string LastName;
    public int Age;
    public string Email;
    public string Id;

    // Parametrli Constructor
    public Person(string firstName, string lastName, int age, string email, string id)
    {
        // thisden istifade ederey sinfin deysenlerne parametr kimi gelen deyerleri menimsetmeliyik
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Age = age;
        this.Email = email;
        this.Id = id;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }

    public void ShowBasicInfo()
    {
       
        Console.WriteLine($"ID: {Id} , Ad: {GetFullName()} , Yas: {Age} , Email: {Email}");
    }
}

// 2. Telebe Sinfin yaradaq
public class Student : Person
{
    public string StudentNumber;
    public string Faculty;
    public double GPA;
    public int Year;

    // Constructor - base ile Person-un constructoruna məlumat göndəririk
    public Student(string firstName, string lastName, int age, string email, string id,
                   string studentNumber, string faculty, double gpa, int year)
                   : base(firstName, lastName, age, email, id)
    {
        this.StudentNumber = studentNumber;
        this.Faculty = faculty;
        this.GPA = gpa;
        this.Year = year;
    }

    public void ShowStudentInfo()
    {
        ShowBasicInfo(); // Person-dan miras aldığımız metod
        Console.WriteLine($"Telebe Nomresi: {StudentNumber} | Fakültə: {Faculty} | Kurs: {Year} | GPA: {GPA}");
    }

    public int CalculateScholarship()
    {
        if (GPA >= 90) return 200;
        else if (GPA >= 80) return 181;
        else if (GPA >= 70) return 158;
        else return 0;
    }
}

// 3. Müellim sinfini yaziriq
public class Teacher : Person
{
    public string Department;
    public string MainSubject;
    public decimal BaseSalary;
    public int ExperienceYears;

    public Teacher(string firstName, string lastName, int age, string email, string id,
                   string department, string mainSubject, decimal baseSalary, int experienceYears)
                   : base(firstName, lastName, age, email, id)
    {
        this.Department = department;
        this.MainSubject = mainSubject;
        this.BaseSalary = baseSalary;
        this.ExperienceYears = experienceYears;
    }

    public void ShowTeacherInfo()
    {
        ShowBasicInfo();
        Console.WriteLine($"Kafedra: {Department} , Fenn: {MainSubject} , Tecrube: {ExperienceYears} il");
    }

    public decimal CalculateSalary()
    {
        return BaseSalary + (ExperienceYears * 50m); // 50m yazırıq çünki decimal tipidir ,decimal  — C# dilində kəsr (onluq) ədədləri yadda saxlamaq üçün istifadə olunan bir məlumat tipidir (data type).
    }
}

// 4. İdarechi sinfin yaziriq
public class Administrator : Person
{
    public string Position;
    public string Department;
    public int AccessLevel;

    public Administrator(string firstName, string lastName, int age, string email, string id,
                         string position, string department, int accessLevel)
                         : base(firstName, lastName, age, email, id)
    {
        this.Position = position;
        this.Department = department;
        this.AccessLevel = accessLevel;
    }


    public void ShowAdminInfo()
    {
        ShowBasicInfo();
        Console.WriteLine($"Vezife: {Position} , Sobe: {Department} , Giris seviyyesi: {AccessLevel}");
    }

    public void GrantAccess(Student student)
    {
        Console.WriteLine($"\n[SİSTEM MESAJI] {this.Position} {GetFullName()},  {student.GetFullName()}  telebe üçün sisteme giriş icazesi verdi.");
    }
}
