using System;
using System.Collections.Generic;

namespace StudentResultsProcessingSystem
{
    // Represents one student: their bio-data, course scores, and computed results.
    class Student
    {
        public string FullName { get; set; }
        public string StudentID { get; set; }
        public string Programme { get; set; }
        public string Level { get; set; }
        public double[] Scores { get; set; }
        public double Total { get; set; }
        public double Average { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }

        public Student()
        {
            Scores = new double[5];
        }
    }

    class Program
    {
        // Number of students the system processes (per assignment requirement).
        const int NumberOfStudents = 3;

        // The 5 courses every student is scored on.
        static readonly string[] CourseNames =
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        // Holds every student record entered during the session.
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults();
                        break;

                    case "2":
                        ViewStudentReport();
                        break;

                    case "3":
                        Console.WriteLine("\nThank you for using the Student Results Processing System.");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("\nInvalid option. Please choose 1, 2 or 3.\n");
                        break;
                }
            }
        }

        // Displays the main menu.
        static void DisplayMenu()
        {
            Console.WriteLine("\n===== STUDENT RESULTS PROCESSING SYSTEM =====\n");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("\nChoose an option: ");
        }

        // Option 1: Collects bio-data and validated course scores for each student.
        static void EnterStudentResults()
        {
            students.Clear();

            for (int i = 1; i <= NumberOfStudents; i++)
            {
                Console.WriteLine($"\nEnter details for Student {i}\n");

                Student student = new Student();

                Console.Write("Enter full name: ");
                student.FullName = Console.ReadLine();

                Console.Write("Enter student ID: ");
                student.StudentID = Console.ReadLine();

                Console.Write("Enter programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Enter level: ");
                student.Level = Console.ReadLine();

                Console.WriteLine();

                for (int c = 0; c < CourseNames.Length; c++)
                {
                    student.Scores[c] = GetValidScore(CourseNames[c]);
                }

                CalculateResults(student);
                students.Add(student);
            }

            Console.WriteLine("\nAll student results have been recorded successfully.");
        }

        // Prompts for a course score and keeps asking until a valid value (0-100) is entered.
        static double GetValidScore(string courseName)
        {
            double score;

            while (true)
            {
                Console.Write($"Enter score for {courseName}: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                {
                    return score;
                }

                Console.WriteLine("Invalid score. Score must be between 0 and 100.");
            }
        }

        // Computes total, average, grade and status for a single student.
        static void CalculateResults(Student student)
        {
            double total = 0;

            foreach (double score in student.Scores)
            {
                total += score;
            }

            double average = total / student.Scores.Length;

            student.Total = total;
            student.Average = average;
            student.Grade = GetGrade(average);
            student.Status = GetStatus(average);
        }

        // Maps an average score to a letter grade.
        static string GetGrade(double average)
        {
            if (average >= 80) return "A";
            if (average >= 70) return "B";
            if (average >= 60) return "C";
            if (average >= 50) return "D";
            return "F";
        }

        // Maps an average score to a pass/fail status.
        static string GetStatus(double average)
        {
            return average >= 50 ? "Passed" : "Failed";
        }

        // Option 2: Displays the full report for every student, plus a class summary.
        static void ViewStudentReport()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("\nNo records found. Please choose option 1 to enter student results first.");
                return;
            }

            Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");

            foreach (Student student in students)
            {
                Console.WriteLine();
                Console.WriteLine($"Student Name: {student.FullName}");
                Console.WriteLine($"Student ID: {student.StudentID}");
                Console.WriteLine($"Programme: {student.Programme}");
                Console.WriteLine($"Level: {student.Level}");
                Console.WriteLine();

                for (int c = 0; c < CourseNames.Length; c++)
                {
                    Console.WriteLine($"{CourseNames[c]}: {student.Scores[c]}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total Score: {student.Total}");
                Console.WriteLine($"Average Score: {student.Average:F1}");
                Console.WriteLine($"Grade: {student.Grade}");
                Console.WriteLine($"Status: {student.Status}");
                Console.WriteLine("--------------------------------------------------");
            }

            DisplayClassSummary();
        }

        // Bonus: highlights the best/lowest performing student and the overall class average.
        static void DisplayClassSummary()
        {
            Student best = students[0];
            Student lowest = students[0];
            double classTotal = 0;

            foreach (Student student in students)
            {
                if (student.Average > best.Average) best = student;
                if (student.Average < lowest.Average) lowest = student;
                classTotal += student.Average;
            }

            double classAverage = classTotal / students.Count;

            Console.WriteLine("\n===== CLASS SUMMARY =====");
            Console.WriteLine($"Best Student   : {best.FullName} (Average: {best.Average:F1})");
            Console.WriteLine($"Lowest Average : {lowest.FullName} (Average: {lowest.Average:F1})");
            Console.WriteLine($"Class Average  : {classAverage:F1}");
        }
    }
}