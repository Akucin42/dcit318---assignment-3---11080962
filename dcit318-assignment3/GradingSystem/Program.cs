using System;
using System.Collections.Generic;
using System.IO;

public class Student
{
    public int Id;
    public string FullName;
    public int Score;

    public Student(int id, string name, int score)
    {
        Id = id;
        FullName = name;
        Score = score;
    }

    public string GetGrade()
    {
        if (Score >= 80) return "A";
        if (Score >= 70) return "B";
        if (Score >= 60) return "C";
        if (Score >= 50) return "D";
        return "F";
    }
}

// Custom exceptions
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string msg) : base(msg) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string msg) : base(msg) { }
}

public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string path)
    {
        var students = new List<Student>();
        using (var reader = new StreamReader(path))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(',');
                if (parts.Length != 3)
                    throw new MissingFieldException("Missing fields in line: " + line);

                if (!int.TryParse(parts[0], out int id))
                    throw new FormatException("Invalid ID format");

                if (!int.TryParse(parts[2], out int score))
                    throw new InvalidScoreFormatException("Invalid score format: " + parts[2]);

                students.Add(new Student(id, parts[1], score));
            }
        }
        return students;
    }

    public void WriteReportToFile(List<Student> students, string path)
    {
        using (var writer = new StreamWriter(path))
        {
            foreach (var s in students)
            {
                writer.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        var processor = new StudentResultProcessor();
        try
        {
            var students = processor.ReadStudentsFromFile("students.txt");
            processor.WriteReportToFile(students, "report.txt");
            Console.WriteLine("Report generated.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Input file not found.");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
