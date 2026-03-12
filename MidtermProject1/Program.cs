using System;
using System.IO;
using System.Collections.Generic;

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
    public int Age;
    public string Address;
    public string ContactNumber;
    public string Course;
    public int Year;
}

class Subject
{
    public string StudentLastName;
    public string SubjectID;
    public string SubjectName;
}

class Grade
{
    public string StudentLastName;
    public string SubjectID;
    public int StudentGrade;
}

class Program
{
    static string folderPath = @"C:\Users\Wendy canada\OneDrive\Desktop\MidtermProject";

    static string studentsFile = Path.Combine(folderPath, "students.json");
    static string subjectsFile = Path.Combine(folderPath, "subjects.json");
    static string gradesFile = Path.Combine(folderPath, "grades.json");
    

    static void Main()
    {
        Menu choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Enroll Student Subject");
            Console.WriteLine("3. Enter Grade");
            Console.WriteLine("4. Show Grade by Student");
            Console.WriteLine("5. Exit");
            Console.Write("Enter Choice: ");

            choice = (Menu)int.Parse(Console.ReadLine());

            switch (choice)
            {
                case Menu.RegisterStudent:
                    RegisterStudent();
                    break;

                case Menu.EnrollStudentSubjects:
                    EnrollSubjects();
                    break;

                case Menu.EnterGrades:
                    EnterGrades();
                    break;

                case Menu.ShowGradeByStudent:
                    ShowGrades();
                    break;

                case Menu.Exit:
                    Console.WriteLine("Program Closed.");
                    break;

                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }

        } while (choice != Menu.Exit);
    }

    // LETTERS VALIDATION
    static bool LettersOnly(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        foreach (char c in input)
        {
            if (char.IsLetter(c))
                return false;
        }
        return true;
    }

    // NUMBERS VALIDATION
    static bool NumbersOnly(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        foreach (char c in input)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }

    static void RegisterStudent()
    {
        Student s = new Student();

        Console.WriteLine("======== Register Student ==========");

        while (true)
        {
            Console.Write("Enter First Name: ");
            string input = Console.ReadLine();

            if (!LettersOnly(input))
            {
                Console.WriteLine(" letters only.");
                continue;
            }

            s.FirstName = input;
            break;
        }

        while (true)
        {
            Console.Write("Enter Middle Initial: ");
            string input = Console.ReadLine();

            if (!LettersOnly(input))
            {
                Console.WriteLine(" letters only.");
                continue;
            }

            s.MiddleInitial = input;
            break;
        }

        while (true)
        {
            Console.Write("Enter Last Name: ");
            string input = Console.ReadLine();

            if (!LettersOnly(input))
            {
                Console.WriteLine(" letters only.");
                continue;
            }

            s.LastName = input;
            break;
        }

        Console.Write("Enter Birthdate (yyyy-mm-dd): ");
        s.Birthdate = Console.ReadLine();

        while (true)
        {
            Console.Write("Enter Age: ");
            string input = Console.ReadLine();

            if (!NumbersOnly(input))
            {
                Console.WriteLine(" Age must be a number.");
                continue;
            }

            s.Age = int.Parse(input);
            break;
        }

        Console.Write("Enter Address: ");
        s.Address = Console.ReadLine();

        while (true)
        {
            Console.Write("Enter Contact Number: ");
            string input = Console.ReadLine();

            if (!NumbersOnly(input))
            {
                Console.WriteLine("11 numbers only.");
                continue;
            }

            s.ContactNumber = input;
            break;
        }

        while (true)
        {
            Console.Write("Enter Course: ");
            string input = Console.ReadLine();

            if (!LettersOnly(input))
            {
                Console.WriteLine("letters only.");
                continue;
            }

            s.Course = input;
            break;
        }

        while (true)
        {
            Console.Write("Enter Year: ");
            string input = Console.ReadLine();

            if (!NumbersOnly(input))
            {
                Console.WriteLine(" Year must be a number.");
                continue;
            }

            s.Year = int.Parse(input);
            break;
        }

        string studentData =
        $"{s.FirstName},{s.MiddleInitial},{s.LastName},{s.Birthdate},{s.Age},{s.Address},{s.ContactNumber},{s.Course},{s.Year}\n";

        File.AppendAllText(studentsFile, studentData);

        Console.WriteLine("Student Registered Successfully!");
        Console.ReadLine();
    }

    static void EnrollSubjects()
    {
        Console.WriteLine("======== Enroll Subject =========");

        for (int i = 1; i <= 9; i++)
        {
            Subject subject = new Subject();

            Console.WriteLine($"\nSubject {i}");

            Console.Write("Student Last Name: ");
            subject.StudentLastName = Console.ReadLine();

            Console.Write("Subject ID: ");
            subject.SubjectID = Console.ReadLine();

            Console.Write("Subject Name: ");
            subject.SubjectName = Console.ReadLine();

            string subjectData =
            $"{subject.StudentLastName},{subject.SubjectID},{subject.SubjectName}\n";

            File.AppendAllText(subjectsFile, subjectData);

            Console.WriteLine("Subject Enrolled Successfully!");
        }
    }

    static void EnterGrades()
    {
        Grade grade = new Grade();

        Console.WriteLine("======== Enter Grade =========");

        Console.Write("Student Last Name: ");
        grade.StudentLastName = Console.ReadLine();

        Console.Write("Subject ID: ");
        grade.SubjectID = Console.ReadLine();

        Console.Write("Grade: ");
        grade.StudentGrade = int.Parse(Console.ReadLine());

        string gradeData =
        $"{grade.StudentLastName},{grade.SubjectID},{grade.StudentGrade}\n";

        File.AppendAllText(gradesFile, gradeData);

        Console.WriteLine("Grade Saved Successfully!");
    }

    static void ShowGrades()
    {
        Console.WriteLine("======== Show Student Grade =========");

        Console.Write("Enter Student Last Name: ");
        string lastName = Console.ReadLine();

        if (File.Exists(gradesFile))
        {
            string[] lines = File.ReadAllLines(gradesFile);

            foreach (string line in lines)
            {
                string[] data = line.Split(',');

                if (data[0].ToLower() == lastName.ToLower())
                {
                    Console.WriteLine($"Subject ID: {data[1]} | Grade: {data[2]}");
                }
            }
        }
        else
        {
            Console.WriteLine("No Grades Found.");
        }
    }
}