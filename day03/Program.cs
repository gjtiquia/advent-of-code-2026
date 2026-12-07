Console.WriteLine("Advent of Code 2026 - Day 3");

// 1 square
// var inputLines = File.ReadAllLines("./input_1_test_01.txt");
// var inputLines = File.ReadAllLines("./input_1_test_02.txt");
// var inputLines = File.ReadAllLines("./input_1_test_03.txt");
// var inputLines = File.ReadAllLines("./input_1_test_04.txt");

// 2 squares
// var inputLines = File.ReadAllLines("./input_1_test_05.txt");
// var inputLines = File.ReadAllLines("./input_1_test_06.txt");
// var inputLines = File.ReadAllLines("./input_1_test_07.txt");
// var inputLines = File.ReadAllLines("./input_1_test_08.txt");

// 5 squares
// var inputLines = File.ReadAllLines("./input_1_test_09.txt");

// 30 squares
// var inputLines = File.ReadAllLines("./input_1_test_10.txt");

// input
var inputLines = File.ReadAllLines("./input_1.txt");

// 1 square
// var inputLines = File.ReadAllLines("./input_1_test_01.txt");
// var inputLines = File.ReadAllLines("./input_2_test_02.txt");
// var inputLines = File.ReadAllLines("./input_2_test_03.txt");
// var inputLines = File.ReadAllLines("./input_2_test_04.txt");

// 6 squares
// var inputLines = File.ReadAllLines("./input_2_test_05.txt");
// var inputLines = File.ReadAllLines("./input_2_test_06.txt");

// 5 squares
// var inputLines = File.ReadAllLines("./input_2_test_07.txt");

// 196 squares
// var inputLines = File.ReadAllLines("./input_2_test_08.txt");


var map = new List<List<bool>>();
foreach (var line in inputLines)
{
    Console.WriteLine(line);

    var mapRow = new List<bool>();
    foreach (var c in line)
        mapRow.Add(c == '#');

    map.Add(mapRow);
}

var mapWidth = map[0].Count;
var mapHeight = map.Count;

Console.WriteLine($"Map: {mapWidth} x {mapHeight}");

var squareCount = 0;
for (int rowIndex = 0; rowIndex < map.Count; rowIndex++)
{
    var mapRow = map[rowIndex];
    for (int colIndex = 0; colIndex < mapRow.Count; colIndex++)
    {
        var isPosTree = mapRow[colIndex];
        if (!isPosTree) continue;

        // iterate over trees in direction to the right and attempt to form a square
        for (int rightColIndex = colIndex + 1; rightColIndex < mapRow.Count; rightColIndex++)
        {
            var isRightPosTree = mapRow[rightColIndex];
            if (!isRightPosTree) continue;

            var squareLength = rightColIndex - colIndex;

            // check bottomRight
            var bottomRightRowIndex = rowIndex + squareLength;
            if (bottomRightRowIndex > mapHeight - 1) continue;

            var isBottomRightPosTree = map[bottomRightRowIndex][rightColIndex];
            if (!isBottomRightPosTree) continue;

            // check bottomLeft
            var bottomLeftRowIndex = bottomRightRowIndex;
            var isBottomLeftPosTree = map[bottomLeftRowIndex][colIndex];
            if (!isBottomLeftPosTree) continue;

            squareCount++;
        }
    }
}

Console.WriteLine($"Squares: {squareCount}");


var rotatedSquareCount = 0;
for (int rowIndex = 0; rowIndex < map.Count; rowIndex++)
{
    var mapRow = map[rowIndex];
    for (int colIndex = 0; colIndex < mapRow.Count; colIndex++)
    {
        var isPosTree = mapRow[colIndex];
        if (!isPosTree) continue;

        // iterate over trees in direction to the right and down and attempt to form a rotated square
        for (int topRightRowIndex = rowIndex; topRightRowIndex < map.Count; topRightRowIndex++)
        {
            for (int topRightColIndex = colIndex + 1; topRightColIndex < mapRow.Count; topRightColIndex++)
            {
                var isTopRightTree = map[topRightRowIndex][topRightColIndex];
                if (!isTopRightTree) continue;

                // Console.WriteLine();
                // Console.WriteLine($"Checking ({colIndex}, {rowIndex}) against ({topRightColIndex}, {topRightRowIndex})...");
                // Console.WriteLine();

                var topRightColDelta = topRightColIndex - colIndex;
                var topRightRowDelta = topRightRowIndex - rowIndex;
                // Console.WriteLine($"TopRightColDelta: {topRightColDelta}, TopRightRowDelta: {topRightRowDelta}");

                // check bottomRight
                var bottomRightRowIndex = topRightRowIndex + topRightColDelta;
                var bottomRightColIndex = topRightColIndex - topRightRowDelta;
                // Console.WriteLine($"BottomRight: {bottomRightColIndex}, {bottomRightRowIndex}");
                if (bottomRightRowIndex > mapHeight - 1) continue;
                if (bottomRightColIndex < 0) continue;

                var isBottomRightPosTree = map[bottomRightRowIndex][bottomRightColIndex];
                if (!isBottomRightPosTree) continue;

                // check bottomLeft
                var bottomLeftRowIndex = rowIndex + topRightColDelta;
                var bottomLeftColIndex = colIndex - topRightRowDelta;
                // Console.WriteLine($"BottomLeft: {bottomLeftColIndex}, {bottomLeftRowIndex}");
                if (bottomLeftRowIndex > mapHeight - 1) continue;
                if (bottomLeftColIndex < 0) continue;

                var isBottomLeftPosTree = map[bottomLeftRowIndex][bottomLeftColIndex];
                if (!isBottomLeftPosTree) continue;

                // Console.WriteLine();
                // Console.WriteLine($"Found Square");
                // Console.WriteLine($"TopRightColDelta: {topRightColDelta}, TopRightRowDelta: {topRightRowDelta}");
                // Console.WriteLine($"TopLeft: {colIndex}, {rowIndex}");
                // Console.WriteLine($"TopRight: {topRightColIndex}, {topRightRowIndex}");
                // Console.WriteLine($"BottomRight: {bottomRightColIndex}, {bottomRightRowIndex}");
                // Console.WriteLine($"BottomLeft: {bottomLeftColIndex}, {bottomLeftRowIndex}");
                // Console.WriteLine();

                rotatedSquareCount++;
            }
        }
    }
}

Console.WriteLine($"Rotated Square Count: {rotatedSquareCount}");
