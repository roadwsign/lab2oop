using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace lab2
{
    public interface IAnalysisStrategy
    {
        List<SearchResult> AnalyzeFile(string xmlPath, SearchParams par);
    }
    public class SAXStrategy : IAnalysisStrategy
    {
        public List<SearchResult> AnalyzeFile(string xmlFilePath, SearchParams par)
        {
            var result = new List<SearchResult>();
            var settings = new XmlReaderSettings { IgnoreWhitespace = true };
            Student currentStudent = null;
            using (var reader = XmlReader.Create(xmlFilePath, settings))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        string elementName = reader.Name;
                        if (elementName.Equals("student", StringComparison.OrdinalIgnoreCase))
                        {
                            currentStudent = new Student();
                            currentStudent.Disciplines = new List<Discipline>();
                            if (reader.HasAttributes)
                            {
                                while (reader.MoveToNextAttribute())
                                {
                                    var aname = reader.Name;
                                    var aval = reader.Value;
                                    if (aname.Equals("name", StringComparison.OrdinalIgnoreCase)) currentStudent.Name = aval;
                                    else if (aname.Equals("faculty", StringComparison.OrdinalIgnoreCase)) currentStudent.Faculty = aval;
                                    else if (aname.Equals("department", StringComparison.OrdinalIgnoreCase)) currentStudent.Department = aval;
                                    else if (aname.Equals("year", StringComparison.OrdinalIgnoreCase))
                                    {
                                        int.TryParse(aval, out int yearAttr);
                                        currentStudent.Year = yearAttr;
                                    }
                                }
                                reader.MoveToElement();
                            }
                        }
                        else if (currentStudent != null && elementName.Equals("name", StringComparison.OrdinalIgnoreCase))
                            currentStudent.Name = reader.ReadElementContentAsString();
                        else if (currentStudent != null && elementName.Equals("faculty", StringComparison.OrdinalIgnoreCase))
                            currentStudent.Faculty = reader.ReadElementContentAsString();
                        else if (currentStudent != null && elementName.Equals("department", StringComparison.OrdinalIgnoreCase))
                            currentStudent.Department = reader.ReadElementContentAsString();
                        else if (currentStudent != null && elementName.Equals("year", StringComparison.OrdinalIgnoreCase))
                        {
                            int.TryParse(reader.ReadElementContentAsString(), out int yearElem);
                            currentStudent.Year = yearElem;
                        }
                        else if (currentStudent != null && elementName.Equals("discipline", StringComparison.OrdinalIgnoreCase))
                        {
                            var discipline = new Discipline();
                            if (reader.HasAttributes)
                            {
                                while (reader.MoveToNextAttribute())
                                {
                                    var an = reader.Name;
                                    var av = reader.Value;
                                    if (an.Equals("title", StringComparison.OrdinalIgnoreCase)) discipline.Title = av;
                                    else if (an.Equals("control", StringComparison.OrdinalIgnoreCase)) discipline.ControlType = av;
                                    else if (an.Equals("date", StringComparison.OrdinalIgnoreCase)) discipline.Date = av;
                                    else if (an.Equals("grade", StringComparison.OrdinalIgnoreCase))
                                    {
                                        int.TryParse(av, out int grade);
                                        discipline.Grade = grade;
                                    }
                                }
                                reader.MoveToElement();
                            }
                            currentStudent.Disciplines.Add(discipline);
                        }
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement)
                    {
                        if (reader.Name.Equals("student", StringComparison.OrdinalIgnoreCase))
                        {
                            if (currentStudent != null)
                            {
                                if (StudentFilter.Matches(currentStudent, par))
                                {
                                    result.AddRange(currentStudent.ToResults());
                                }
                                currentStudent = null;
                            }
                        }
                    }
                }
            }
            return result;
        }
    }
    public class DOMStrategy : IAnalysisStrategy
    {
        public List<SearchResult> AnalyzeFile(string xmlFilePath, SearchParams par)
        {
            var result = new List<SearchResult>();
            var doc = new XmlDocument();
            doc.Load(xmlFilePath);
            var nodes = doc.GetElementsByTagName("student");
            foreach (XmlNode node in nodes)
            {
                var s = new Student();
                s.Disciplines = new List<Discipline>();
                if (node.Attributes != null)
                {
                    var a = node.Attributes["name"]?.Value; if (a != null) s.Name = a;
                    var f = node.Attributes["faculty"]?.Value; if (f != null) s.Faculty = f;
                    var d = node.Attributes["department"]?.Value; if (d != null) s.Department = d;
                    var y = node.Attributes["year"]?.Value;
                    if (y != null && int.TryParse(y, out int yearAttr)) s.Year = yearAttr;
                }
                foreach (XmlNode child in node.ChildNodes)
                {
                    if (child.NodeType != XmlNodeType.Element) continue;
                    if (child.Name.Equals("discipline", StringComparison.OrdinalIgnoreCase))
                    {
                        var di = new Discipline();
                        if (child.Attributes != null)
                        {
                            int.TryParse(child.Attributes["grade"]?.Value, out int grade);
                            di.Grade = grade;
                            di.Title = child.Attributes["title"]?.Value;
                            di.ControlType = child.Attributes["control"]?.Value;
                            di.Date = child.Attributes["date"]?.Value;
                        }
                        s.Disciplines.Add(di);
                    }
                    else if (child.Name.Equals("name", StringComparison.OrdinalIgnoreCase)) s.Name = child.InnerText;
                    else if (child.Name.Equals("faculty", StringComparison.OrdinalIgnoreCase)) s.Faculty = child.InnerText;
                    else if (child.Name.Equals("department", StringComparison.OrdinalIgnoreCase)) s.Department = child.InnerText;
                    else if (child.Name.Equals("year", StringComparison.OrdinalIgnoreCase))
                    {
                        int.TryParse(child.InnerText, out int yearElem);
                        s.Year = yearElem;
                    }
                }
                if (StudentFilter.Matches(s, par))
                {
                    result.AddRange(s.ToResults());
                }
            }
            return result;
        }
    }
    public class LINQStrategy : IAnalysisStrategy
    {
        public List<SearchResult> AnalyzeFile(string xmlFilePath, SearchParams par)
        {
            var doc = XDocument.Load(xmlFilePath);
            var result = new List<SearchResult>();
            var students = from node in doc.Descendants()
                           where node.Name.LocalName.Equals("student", StringComparison.OrdinalIgnoreCase)
                           select new Student
                           {
                               Name = (string)node.Attribute("name") ?? (string)node.Element("name"),
                               Faculty = (string)node.Attribute("faculty") ?? (string)node.Element("faculty"),
                               Department = (string)node.Attribute("department") ?? (string)node.Element("department"),
                               Year = (int?)node.Attribute("year") ?? (int?)node.Element("year") ?? 0,
                               Disciplines = (from d in node.Elements()
                                              where d.Name.LocalName.Equals("discipline", StringComparison.OrdinalIgnoreCase)
                                              select new Discipline
                                              {
                                                  Title = (string)d.Attribute("title"),
                                                  ControlType = (string)d.Attribute("control"),
                                                  Date = (string)d.Attribute("date"),
                                                  Grade = (int?)d.Attribute("grade") ?? 0
                                              }).ToList()
                           };
            foreach (var s in students)
            {
                if (StudentFilter.Matches(s, par))
                {
                    result.AddRange(s.ToResults());
                }
            }
            return result;
        }
    }
    public class AnalysisManager
    {
        private IAnalysisStrategy _strategy;
        public void setStrategy(IAnalysisStrategy strategy)
        {
            _strategy = strategy;
        }
        public List<SearchResult> ExecuteAnalysis(string xmlPath, SearchParams par)
        {
            if (_strategy == null)
            {
                throw new InvalidOperationException("Strategy not set");
            }
            return _strategy.AnalyzeFile(xmlPath, par);
        }
        private List<string> PreloadAttributeValues(string xmlPath, string elementName, string attributeName)
        {
            try
            {
                var doc = XDocument.Load(xmlPath);
                var values = doc.Descendants(elementName)
                                .Attributes(attributeName)
                                .Select(attr => attr.Value)
                                .Distinct()
                                .OrderBy(val => val)
                                .ToList();
                return values;
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }
        public List<string> PreloadFaculties(string filePath)
        {
            return PreloadAttributeValues(filePath, "student", "faculty");
        }
        public List<string> PreloadDepartments(string filePath)
        {
            return PreloadAttributeValues(filePath, "student", "department");
        }
    }
}