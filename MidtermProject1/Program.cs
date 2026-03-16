using System;
using System.IO;
using System.Text.Json;

enum Menu
{
    RegisterStudent = 1,
    EnrollStudentSubjects,
    EnterGrades,
    ShowGradeByStudent,
    Exit
}

class Student
{
    public string FirstName;
    public string MiddleInitial;
    public string LastName;
    public string Birthdate;
    public string Age;
    public string Address;
    public string ContactNumber;
    public string Course;
    public string Year;
    public List<string> SubjectsGrades; // list of "Subject:Grade"
}

class Program
{
    static string folderPath = @"C:\Users\Wnzs Canada\OneDrive\Desktop\wendy";
    static string dataFile = Path.Combine(folderPath, "students_data.txt");

    static List<string> validSubjects = new List<string>
    {
        "Theo 102A",
        "IT 104B",
        "Rizal 101A",
        "IT 106A",
        "GEC 104A",
        "GEC 103A",
        "PE 102A",
        "COMP 102IT",
        "IT 104A",
        "IT 105A"
    };

    static List<Student> students = new List<Student>();

    static void Main()
    {
        LoadStudents(); // load existing students from file

        Menu choice = 0;
        do
        {
            Console.Clear();
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Enroll Student Subject");
            Console.WriteLine("3. Enter Grade");
            Console.WriteLine("4. Show Grade by Student");
            Console.WriteLine("5. Exit");
            Console.Write("Enter Choice: ");

            string input = Console.ReadLine();
            if (!int.TryParse(input, out int numInput))
            {
                Console.WriteLine("Invalid Input!");
                Console.ReadKey();
                continue;
            }

            choice = (Menu)numInput;

            switch (choice)
            {
                case Menu.RegisterStudent: RegisterStudent(); break;
                case Menu.EnrollStudentSubjects: EnrollSubjects(); break;
                case Menu.EnterGrades: EnterGrades(); break;
                case Menu.ShowGradeByStudent: ShowGrades(); break;
                case Menu.Exit: Console.WriteLine("Program Closed."); break;
                default: Console.WriteLine("Invalid Choice."); break;
            }

            Console.ReadKey();
        } while (choice != Menu.Exit);

        SaveStudents(); // save all students back to file
    }

    static bool LettersOnly(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        foreach (char c in input) if (!char.IsLetter(c)) return false;
        return true;
    }

    static bool NumbersOnly(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        foreach (char c in input) if (!char.IsDigit(c)) return false;
        return true;
    }

    static void RegisterStudent()
    {
        Student s = new Student();
        s.SubjectsGrades = new List<string>();

        Console.WriteLine("======== Register Student ==========");

        while (true)
        {
            Console.Write("Enter First Name: ");
            string input = Console.ReadLine();
            if (!LettersOnly(input)) { Console.WriteLine("Letters only."); continue; }
            s.FirstName = input; break;
        }

        while (true)
        {
            Console.Write("Enter Middle Initial: ");
            string input = Console.ReadLine();
            if (!LettersOnly(input)) { Console.WriteLine("Letters only."); continue; }
            s.MiddleInitial = input; break;
        }

        while (true)
        {
            Console.Write("Enter Last Name: ");
            string input = Console.ReadLine();
            if (!LettersOnly(input)) { Console.WriteLine("Letters only."); continue; }
            s.LastName = input; break;
        }

        Console.Write("Enter Birthdate (yyyy-mm-dd): ");
        s.Birthdate = Console.ReadLine();

        while (true)
        {
            Console.Write("Enter Age: ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) { s.Age = input; break; }
            Console.WriteLine("Age cannot be empty.");
        }

        Console.Write("Enter Address: ");
        s.Address = Console.ReadLine();

        while (true)
        {
            Console.Write("Enter Contact Number (11 digits starting with 09): ");
            string input = Console.ReadLine();
            if (NumbersOnly(input) && input.Length == 11 && input.StartsWith("09"))
            { s.ContactNumber = input; break; }
            else { Console.WriteLine("Invalid Contact Number."); }
        }

        Console.Write("Enter Course: ");
        s.Course = Console.ReadLine();

        while (true)
        {
            Console.Write("Enter Year: ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) { s.Year = input; break; }
            Console.WriteLine("Year cannot be empty.");
        }

        students.Add(s);
        Console.WriteLine("Student Registered Successfully!");
    }

    static void EnrollSubjects()
    {
        Console.Write("Enter Last Name of Student: ");
        string lastName = Console.ReadLine();

        Student s = students.Find(st => st.LastName == lastName);
        if (s == null) { Console.WriteLine("Student not found."); return; }

        Console.WriteLine("Available Subjects:");
        for (int i = 0; i < validSubjects.Count; i++)
            Console.WriteLine($"{i + 1}. {validSubjects[i]}");

        Console.Write("Enter subject number to enroll: ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int subChoice) || subChoice < 1 || subChoice > validSubjects.Count)
        { Console.WriteLine("Invalid choice."); return; }

        string selectedSubject = validSubjects[subChoice - 1];

        if (!s.SubjectsGrades.Contains(selectedSubject + ":"))
            s.SubjectsGrades.Add(selectedSubject + ":");

        Console.WriteLine("Subject enrolled successfully!");
    }

    static void EnterGrades()
    {
        Console.Write("Enter Last Name of Student: ");
        string lastName = Console.ReadLine();

        Student s = students.Find(st => st.LastName == lastName);
        if (s == null) { Console.WriteLine("Student not found."); return; }

        if (s.SubjectsGrades.Count == 0) { Console.WriteLine("No subjects enrolled."); return; }

        Console.WriteLine("Subjects:");
        for (int i = 0; i < s.SubjectsGrades.Count; i++)
        {
            string[] sg = s.SubjectsGrades[i].Split(':');
            Console.WriteLine($"{i + 1}. {sg[0]} (Current Grade: {(string.IsNullOrEmpty(sg[1]) ? "None" : sg[1])})");
        }

        Console.Write("Enter subject number to add/update grade: ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int subNum) || subNum < 1 || subNum > s.SubjectsGrades.Count)
        { Console.WriteLine("Invalid choice."); return; }

        Console.Write("Enter Grade: ");
        string grade = Console.ReadLine();

        string subjectName = s.SubjectsGrades[subNum - 1].Split(':')[0];
        s.SubjectsGrades[subNum - 1] = subjectName + ":" + grade;

        Console.WriteLine("Grade updated successfully!");
    }

    static void ShowGrades()
    {
        Console.Write("Enter Last Name of Student: ");
        string lastName = Console.ReadLine();

        Student s = students.Find(st => st.LastName == lastName);
        if (s == null) { Console.WriteLine("Student not found."); return; }

        Console.WriteLine($"Student: {s.FirstName} {s.MiddleInitial} {s.LastName}");
        Console.WriteLine("Subjects & Grades:");
        if (s.SubjectsGrades.Count == 0) Console.WriteLine("No subjects enrolled.");
        else
        {
            foreach (var sg in s.SubjectsGrades)
            {
                string[] parts = sg.Split(':');
                Console.WriteLine($" - {parts[0]} : {(string.IsNullOrEmpty(parts[1]) ? "No grade" : parts[1])}");
            }
        }
    }

    static void LoadStudents()
    {
        if (!File.Exists(dataFile)) return;

        string[] lines = File.ReadAllLines(dataFile);
        foreach (var line in lines)
        {
            string[] parts = line.Split('|');
            Student s = new Student
            {
                LastName = parts[0],
                FirstName = parts[1],
                MiddleInitial = parts[2],
                Birthdate = parts[3],
                Age = parts[4],
                Address = parts[5],
                ContactNumber = parts[6],
                Course = parts[7],
                Year = parts[8],
                SubjectsGrades = new List<string>()
            };
            if (parts.Length > 9 && !string.IsNullOrEmpty(parts[9]))
            {
                string[] subs = parts[9].Split(',');
                foreach (var sub in subs) s.SubjectsGrades.Add(sub);
            }
            students.Add(s);
        }
    }

    static void SaveStudents()
    {
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        List<string> lines = new List<string>();
        foreach (var s in students)
        {
            string subjGrades = string.Join(",", s.SubjectsGrades);
            string line = $"{s.LastName}|{s.FirstName}|{s.MiddleInitial}|{s.Birthdate}|{s.Age}|{s.Address}|{s.ContactNumber}|{s.Course}|{s.Year}|{subjGrades}";
            lines.Add(line);
        }
        File.WriteAllLines(dataFile, lines);
    }
}