namespace AdventOfCode11.Tools.Extensions;

public static partial class StringExtensions
{
    [GeneratedRegex(@"-\d+|\d+")]
    private static partial Regex ParseNumbers();
    
    extension(string source)
    {
        public string ConcatInOrder(string b)
        {
            return string.Compare(source, b, StringComparison.Ordinal) < 0 ? source + b : b + source;
        }
        
        public string RemoveWhitespace()
        {
            var builder = new StringBuilder(source.Length);
            foreach (var c in source.Where(c => !char.IsWhiteSpace(c)))
                builder.Append(c);
            return source.Length == builder.Length ? source : builder.ToString();
        }
        
        public List<string> ToStringList => [.. source.Split("\n")];

        public List<List<int>> ToIntegerLists =>
        [
            .. source.Split("\n")
                .Select(line => ParseNumbers().Matches(line).Select(match => int.Parse(match.Value, CultureInfo.InvariantCulture)).ToList())
        ];
    }
}