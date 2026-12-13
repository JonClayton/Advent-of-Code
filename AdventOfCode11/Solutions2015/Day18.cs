namespace AdventOfCode11.Solutions2015;

public class Day18 : Solution
{
    private HashSet<Vector2> _corners = [];
    private Map<bool> _lightGrid = null!;

    protected override long FirstSolution(string input)
    {
        return GeneralSolution(input);
    }

    protected override long SecondSolution(string input)
    {
        return GeneralSolution(input, true);
    }

    private long GeneralSolution(string input, bool isSecondSolution = false)
    {
        _lightGrid =
            new Map<bool>([.. Tools.Maps.Tools.CreateGrid(input).Select(line => line.Select(c => c == '#').ToList())],
                Vector2.Zero);
        var size = input.StringList.Count - 1;
        _corners =
        [
            Vector2.Zero, Vector2.UnitX * size, Vector2.UnitY * size,
            Vector2.UnitX * size + Vector2.UnitY * size
        ];
        if (isSecondSolution)
            foreach (var vector in _corners)
                _lightGrid.Locations[vector].Value = true;
        var iterations = input.Length == 6 ? 5 : 100;
        while (iterations > 0)
        {
            iterations--;
            var updates = CalculateUpdates(isSecondSolution);
            ExecuteUpdate(updates);
        }

        return _lightGrid.Locations.Values.Count(location => location.Value);
    }

    private List<Vector2> CalculateUpdates(bool isSecondSolution)
    {
        return
        [
            .. _lightGrid.Locations.Values.Where(IsStateChanged)
                .Select(location => location.Coordinates)
        ];

        bool IsStateChanged(Location<bool> locationWithNeighbors)
        {
            if (isSecondSolution && _corners.Contains(locationWithNeighbors.Coordinates))
                return !locationWithNeighbors.Value;
            var countNeighborsOn = locationWithNeighbors.Neighbors.Values.Count(neighbor => neighbor.Value);
            if (countNeighborsOn == 3) return !locationWithNeighbors.Value;
            return countNeighborsOn != 2 && locationWithNeighbors.Value;
        }
    }

    private void ExecuteUpdate(List<Vector2> updates)
    {
        updates.ForEach(update => _lightGrid.Locations[update].Value ^= true);
    }
}