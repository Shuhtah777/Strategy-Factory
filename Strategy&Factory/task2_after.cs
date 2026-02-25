using System.Text.RegularExpressions;

public record Finding(string Code, string Message);

public interface IRule
{
    Finding? Check(string input);
}


public class MinLengthRule : IRule
{
    private readonly int _min;

    public MinLengthRule(int min = 5) => _min = min;

    public Finding? Check(string input) =>
        input.Length < _min
            ? new Finding("MinLength", $"Too short: мінімум {_min} символів, отримано {input.Length}")
            : null;
}

public class NoDigitsRule : IRule
{
    public Finding? Check(string input) =>
        Regex.IsMatch(input, @"\d")
            ? new Finding("NoDigits", "Contains digits: цифри заборонені")
            : null;
}

public class NoSpacesRule : IRule
{
    public Finding? Check(string input) =>
        input.Contains(' ')
            ? new Finding("NoSpaces", "Contains spaces: пробіли заборонені")
            : null;
}

public class StartsWithUpperRule : IRule
{
    public Finding? Check(string input) =>
        input.Length > 0 && !char.IsUpper(input[0])
            ? new Finding("StartsWithUpper", "Must start with uppercase: перша літера має бути великою")
            : null;
}


public enum AnalysisMode { Strict, Lenient, Custom }

public static class RuleFactory
{
    public static IReadOnlyList<IRule> Create(AnalysisMode mode) => mode switch
    {
        AnalysisMode.Strict => new IRule[]
        {
            new MinLengthRule(min: 8),
            new NoDigitsRule(),
            new NoSpacesRule(),
            new StartsWithUpperRule(),
        },

        AnalysisMode.Lenient => new IRule[]
        {
            new MinLengthRule(min: 3),
        },

        AnalysisMode.Custom => new IRule[]
        {
            new MinLengthRule(min: 5),
            new NoDigitsRule(),
        },

        _ => throw new ArgumentOutOfRangeException(nameof(mode), $"Невідомий режим: {mode}")
    };
}


public class Analyzer
{
    private readonly IReadOnlyList<IRule> _rules;

    public Analyzer(IReadOnlyList<IRule> rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public List<Finding> Run(string input)
    {
        var findings = new List<Finding>();

        foreach (var rule in _rules)
        {
            var finding = rule.Check(input);
            if (finding is not null)
                findings.Add(finding);
        }

        return findings;
    }
}


class task2_after
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var inputs = new[] { "hi2", "Hello World", "Valid", "Perfect" };

        foreach (var mode in Enum.GetValues<AnalysisMode>())
        {
            Console.WriteLine($"\n{'=',0}=== Режим: {mode} ===");
            var rules = RuleFactory.Create(mode);
            var analyzer = new Analyzer(rules);

            foreach (var input in inputs)
            {
                var findings = analyzer.Run(input);
                var status = findings.Count == 0 ? " OK" : $" {findings.Count} помилок";
                Console.WriteLine($"  \"{input}\" → {status}");
                foreach (var f in findings)
                    Console.WriteLine($"    [{f.Code}] {f.Message}");
            }
        }

        Console.WriteLine("\n=== Довільний набір правил (без фабрики) ===");
        var customAnalyzer = new Analyzer(new IRule[]
        {
            new StartsWithUpperRule(),
            new NoSpacesRule(),
        });
        Console.WriteLine(customAnalyzer.Run("hello world").Count + " findings для 'hello world'");
        Console.WriteLine(customAnalyzer.Run("HelloWorld").Count + " findings для 'HelloWorld'");
    }
}