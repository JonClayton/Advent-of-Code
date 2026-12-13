namespace AdventOfCode11.Tools.Extensions;

public static partial class StringExtensions
{
    [GeneratedRegex(@"-\d+|\d+")]
    private static partial Regex ParseNumbers();

    extension(string source)
    {
        public List<int> Integers =>
        [
            .. ParseNumbers().Matches(source).Select(match => int.Parse(match.Value, CultureInfo.InvariantCulture))
        ];

        public List<List<int>> IntegerLists => [.. source.Split("\n").Select(line => line.Integers)];

        public List<long> Longs =>
        [
            .. ParseNumbers().Matches(source).Select(match => long.Parse(match.Value, CultureInfo.InvariantCulture))
        ];

        public List<List<string>> Separated
        {
            get
            {
                var list = source.StringList;
                var index = list.FindIndex(string.IsNullOrEmpty);
                if (index == -1) return [list];
                return
                [
                    list[..index], list[(index + 1)..]
                ];
            }
        }

        public List<string> StringList => [.. source.Split("\n")];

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
    }
}