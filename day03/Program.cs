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

var map = new List<List<bool>>();
foreach (var line in inputLines)
{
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

