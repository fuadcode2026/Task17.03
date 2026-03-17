class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" universitetin idare etme sistemi \n");

        // 1. telebelerin yaradaq
        Student student1 = new Student("Fuad", "Movsumov", 20, "fuadcode@edu.az", "S001", "10101", "İT", 88.5, 2);
        Student student2 = new Student("Aydan", "Alakbarova", 21, "aydan" +
            "@edu.az", "S002", "10102", "Tarix", 92.0, 3);
        Student student3 = new Student("Orxan", "Aliyev", 19, "orxan@edu.az", "S003", "10103", "Kompüter Elmləri", 68.5, 1);

        // 2.muellimleri yaradaq
        Teacher teacher1 = new Teacher("Cavid", "Huseynov", 45, "cavid@edu.az", "T001", "Proqramlaşdırma", "C#", 800m, 15);
        Teacher teacher2 = new Teacher("Leyla", "Quliyeva", 35, "leyla@edu.az", "T002", "Riyaziyyat", "diskret Riyaziyyat", 700m, 8);

        // 3. 
        Administrator admin = new Administrator("Reşad", "Nebiyev", 50, "admin@edu.az", "A001", "Dekan", "İT Fakültəsi", 5);

        // -melumlari gosterek ve yaradiriq

        Console.WriteLine("telebeler");
        student1.ShowStudentInfo();
        Console.WriteLine($"Teqaud: {student1.CalculateScholarship()} AZN\n");

        student2.ShowStudentInfo();
        Console.WriteLine($"Teqaud: {student2.CalculateScholarship()} AZN\n");

        student3.ShowStudentInfo();
        Console.WriteLine($"Teqaud: {student3.CalculateScholarship()} AZN\n");

        Console.WriteLine(" Muellimler");
        teacher1.ShowTeacherInfo();
        Console.WriteLine($"Maaş: {teacher1.CalculateSalary()} AZN\n");


        teacher2.ShowTeacherInfo();
        Console.WriteLine($"Maaş: {teacher2.CalculateSalary()} AZN\n");

        Console.WriteLine("idareci");
        admin.ShowAdminInfo();

        // 5 Admin vastesiynen telebeye icaze verik



        admin.GrantAccess(student1);

        
        Console.WriteLine("\n umumi statistika");

        int totalScholarship = student1.CalculateScholarship() + student2.CalculateScholarship() + student3.CalculateScholarship();
        decimal totalSalary = teacher1.CalculateSalary() + teacher2.CalculateSalary();

        Console.WriteLine($"umumi teqaud xerci: {totalScholarship} AZN");
        Console.WriteLine($"umimi maas xerci: {totalSalary} AZN");

        Console.ReadLine(); 
    }
}