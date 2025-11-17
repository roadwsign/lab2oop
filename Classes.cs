using System;
using System.Collections.Generic;
using System.Linq;

namespace lab2
{
    public static class StudentFilter
    {
        public static bool Matches(Student s, SearchParams p)
        {
            if (p == null) return true;
            if (!string.IsNullOrWhiteSpace(p.Name) &&
                (s.Name == null || !s.Name.Contains(p.Name, StringComparison.OrdinalIgnoreCase)))
                return false;
            if (!string.IsNullOrWhiteSpace(p.Faculty) &&
                (s.Faculty == null || !s.Faculty.Equals(p.Faculty, StringComparison.OrdinalIgnoreCase)))
                return false;
            if (p.Year.HasValue && s.Year != p.Year.Value)
                return false;
            if (!string.IsNullOrWhiteSpace(p.Department))
            {
                if (p.Department.Equals("N/A", StringComparison.OrdinalIgnoreCase))
                {
                    if (s.Year > 2) return false;
                }
                else
                {
                    if (s.Year <= 2) return false;
                    if (s.Department == null || !s.Department.Equals(p.Department, StringComparison.OrdinalIgnoreCase))
                        return false;
                }
            }
            if (!string.IsNullOrWhiteSpace(p.Keyword))
            {
                var keyword = p.Keyword.ToLower();
                bool ok =
                    (s.Name?.ToLower().Contains(keyword) ?? false) ||
                    (s.Faculty?.ToLower().Contains(keyword) ?? false) ||
                    (s.Department?.ToLower().Contains(keyword) ?? false) ||
                    s.Disciplines.Any(d => d.Title?.ToLower().Contains(keyword) ?? false);

                if (!ok) return false;
            }

            return true;
        }
    }
    public class SearchResult
    {
        public string Name { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public int Year { get; set; }
        public string DisciplineTitle { get; set; }
        public string ControlType { get; set; }
        public string Date { get; set; }
        public int Grade { get; set; }
    }
    public class Student
    {
        public string Name { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public int Year { get; set; }
        public List<Discipline> Disciplines { get; set; }
        public Student()
        {
            Disciplines = new List<Discipline>();
        }
        public IEnumerable<SearchResult> ToResults()
        {
            foreach (var d in Disciplines)
            {
                yield return new SearchResult
                {
                    Name = this.Name,
                    Faculty = this.Faculty,
                    Department = this.Department,
                    Year = this.Year,
                    DisciplineTitle = d.Title,
                    ControlType = d.ControlType,
                    Date = d.Date,
                    Grade = d.Grade
                };
            }
        }
    }
    public class Discipline
    {
        public string Title { get; set; }
        public string ControlType { get; set; }
        public string Date { get; set; }
        public int Grade { get; set; }
    }
    public class SearchParams
    {
        public string Name { get; set; }
        public string Faculty { get; set; }
        public string Department { get; set; }
        public int? Year { get; set; }
        public string Keyword { get; set; }
    }
}