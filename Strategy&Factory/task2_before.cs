using System.Text.RegularExpressions;

namespace Strategy_Factory
{
    public class Analyzer
    {
        public List<Finding> Run(string input)
        {
            var findings = new List<Finding>();
            if (input.Length < 5)
                findings.Add(new Finding("MinLength", "Too short"));
            if (Regex.IsMatch(input, @"\d"))
                findings.Add(new Finding("NoDigits", "Contains digits"));
            return findings;
        }
    }
}