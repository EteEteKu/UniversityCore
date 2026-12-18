using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityCore;

public enum GradeType
{
    Homework,   
    Quiz,       
    Midterm,    
    Final,      
    Project     
}

public class Grade
{
    private readonly GradeType _type;
    private readonly Dictionary<string, double> _rubrics;

    public GradeType Type => _type;

    public int Weight => _type switch
    {
        GradeType.Homework => 1,
        GradeType.Quiz => 2,
        GradeType.Midterm => 3,
        GradeType.Final => 4,
        GradeType.Project => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(_type))
    };
    public double Score
    {
        get
        {
            if (_rubrics.Count == 0) return 0; 

            double avg = _rubrics.Values.Average();
            if (avg < 0) return 0;
            if (avg > 100) return 100;
            return avg;
        }
    }

    public Grade(GradeType type)
    {
        _type = type;
        _rubrics = new Dictionary<string, double>();
    }

    public Grade(GradeType type, IDictionary<string, double> rubrics)
    {

        _type = type;
        _rubrics = new Dictionary<string, double>();
        foreach (var kv in rubrics)
            SetRubric(kv.Key, kv.Value);
    }

    private void OnScoreChanged(double oldScore, double newScore)
    {
        Console.WriteLine($"Изменение оценки {oldScore} -> {newScore}");
    }

    public double GetRubric(string rubricName)
    {

        if (_rubrics.TryGetValue(rubricName, out double value))
            return value;

        throw new KeyNotFoundException($"Рубрики '{rubricName}' не существует");
    }

    public void SetRubric(string rubricName, double x)
    {
        if (x < 0 || x > 100)
            throw new ArgumentOutOfRangeException(nameof(x), "Диапазон значения рубрики 0-100");

        double oldScore = Score;
        _rubrics[rubricName] = x;
        double newScore = Score;

        if (oldScore != newScore)
            OnScoreChanged(oldScore, newScore);
    }

    public void RemoveRubric(string rubricName)
    {

        if (!_rubrics.Remove(rubricName))
            throw new KeyNotFoundException($"Рубрики '{rubricName}' не существует");
    }


    public char CalculateLetterGrade() => Score switch
    {
        < 20 => 'F',
        < 40 => 'D',
        < 60 => 'C',
        < 80 => 'B',
        < 100 => 'A',
        _ => 'A'
    };

    public Grade Combine(Grade other)
    {
        if (other is null)
            throw new ArgumentNullException(nameof(other));


        var merged = new Dictionary<string, double>();

        foreach (var kv in this._rubrics)
        {
            if (other._rubrics.TryGetValue(kv.Key, out double otherVal))
                merged[kv.Key] = (kv.Value + otherVal) / 2.0;
            else
                merged[kv.Key] = kv.Value;
        }

        foreach (var kv in other._rubrics)
        {
            if (!merged.ContainsKey(kv.Key))
                merged[kv.Key] = kv.Value;
        }

        return new Grade(this.Type, merged);
    }

    public override bool Equals(object? obj)
        => obj is Grade other && other.Type == Type;

    public override int GetHashCode() => Type.GetHashCode();

    public static bool operator ==(Grade? a, Grade? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Grade? a, Grade? b) => !(a == b);

    public override string ToString()
        => $"Grade [{Type}, weight={Weight}]: {Score:F2} ({CalculateLetterGrade()}), rubrics={_rubrics.Count}";
}