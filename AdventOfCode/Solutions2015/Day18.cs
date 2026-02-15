namespace AdventOfCode.Solutions2015;

public class Day18 : Solution<long?>
{
    private HashSet<Vector2> _corners = [];
    private MapWithNeighbors<LocationWithNeighbors<bool>, bool> _lightGrid = null!;

    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        _lightGrid =
            new MapWithNeighbors<LocationWithNeighbors<bool>, bool>(input.Strings,
                c => new LocationWithNeighbors<bool>(c == '#'), true);
        _corners =
        [
            Vector2.Zero, Vector2.UnitX * (_lightGrid.XRange - 1), Vector2.UnitY * (_lightGrid.YRange - 1),
            Vector2.UnitX * (_lightGrid.XRange - 1) + Vector2.UnitY * (_lightGrid.YRange - 1)
        ];
        if (isSecondSolution)
            foreach (var vector in _corners)
                _lightGrid.Locations[vector].Value = true;
        var iterations = _lightGrid.XRange == 6 ? 5 : 100;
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
        return _lightGrid.Locations.Values.Where(IsStateChanged)
            .Select(location => location.Coordinates).ToList();

        bool IsStateChanged(LocationWithNeighbors<bool> locationWithNeighbors)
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