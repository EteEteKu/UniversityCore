using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UniversityCore;

public class Transcript
{
    public int StudentId { get; }

    private readonly Dictionary<string, List<Grade>> _courses = new();

    public Transcript(int studentId)
    {
        StudentId = studentId;
    }

    public double GPA
    {
        get
        {
            var all = _courses.Values.SelectMany(list => list).ToList();
            return GradeCalculator.CalculateWeightedAverage(all);
        }
    }

    public void AddGrade(string courseCode, Grade grade)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || grade is null) return;

        if (!_courses.TryGetValue(courseCode, out var list))
        {
            list = new List<Grade>();
            _courses[courseCode] = list;
        }
        list.Add(grade);
    }


    public List<Grade> GetGrades(string courseCode)
    {
        if (courseCode is null) return new List<Grade>();
        return _courses.TryGetValue(courseCode, out var list)? new List<Grade>(list): new List<Grade>();
    }

    public double GetCourseGPA(string courseCode)
    {
        var grades = GetGrades(courseCode);
        return GradeCalculator.CalculateWeightedAverage(grades);
    }


    public double GetSemesterGPA(int semester)
    {
        var all = _courses.Values.SelectMany(list => list).ToList();
        if (all.Count == 0) return 0;

        int half = (all.Count + 1) / 2;
        var slice = semester switch
        {
            1 => all.Take(half).ToList(),
            2 => all.Skip(half).ToList(),
            _ => new List<Grade>()
        };
        return GradeCalculator.CalculateWeightedAverage(slice);
    }

    public string GetTranscriptReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Transcript for student: {StudentId}");
        sb.AppendLine($"Overall GPA: {GPA:F2}");
        sb.AppendLine(new string('-', 40));

        foreach (var course in _courses)
        {
            double gpa = GradeCalculator.CalculateWeightedAverage(course.Value);
            char letter = GradeCalculator.ConvertToLetterGrade(gpa);
            sb.AppendLine($"{course.Key,-10} | GPA: {gpa,6:F2} | {letter} | grades: {course.Value.Count}");
        }

        return sb.ToString();
    }
}

class CourseResult
{
    public readonly string CourseCode;
    public readonly double GPA;
    public readonly char LetterGrade;

    public CourseResult(string courseCode, double gpa)
    {
        CourseCode = courseCode;
        GPA = gpa;
        LetterGrade = GradeCalculator.ConvertToLetterGrade(gpa);
    }

    public override string ToString()
        => $"{CourseCode}: {GPA:F2} ({LetterGrade})";
}