using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityCore;

public static class GradeCalculator
{
    public static double CalculateWeightedAverage(Grade[] grades)
    {
        if (grades == null || grades.Length == 0)
            return 0;

        return CalculateWeightedAverage(grades.ToList());
    }


    public static double CalculateWeightedAverage(List<Grade> grades)
    {
        if (grades == null || grades.Count == 0)
            return 0;

        double totalScore = 0;
        double totalWeight = 0;

        foreach (var grade in grades)
        {
            totalScore += grade.Score * grade.Weight;
            totalWeight += grade.Weight;
        }

        return totalWeight == 0 ? 0 : totalScore / totalWeight;
    }


    public static double CalculateWeightedAverage(Dictionary<GradeType, List<Grade>> gradesByType)
    {
        if (gradesByType == null || gradesByType.Count == 0)
            return 0;


        var allGrades = gradesByType.Values.SelectMany(list => list).ToList();
        return CalculateWeightedAverage(allGrades);
    }

    public static char ConvertToLetterGrade(double gpa)
    {
        return gpa switch
        {
            < 20 => 'F',
            < 40 => 'D',
            < 60 => 'C',
            < 80 => 'B',
            < 100 => 'A',
            _ => 'A' 
        };
    }

    public static double ConvertGPAToScore(double gpa)
    {
        return Math.Clamp(gpa, 0, 100);
    }
}