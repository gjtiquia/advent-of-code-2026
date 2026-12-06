Console.WriteLine("Advent of Code 2026 - Day 2");

// var programInput = File.ReadAllLines("./input_test_1.txt")[0];
// var programInput = File.ReadAllLines("./input_test_2.txt")[0];
// var programInput = File.ReadAllLines("./input_test_3.txt")[0];
// var programInput = File.ReadAllLines("./input_test_4.txt")[0];
var programInput = File.ReadAllLines("./input_1.txt")[0];

var pattern = "roygbv";

var currentIndex = 0;

var totalDistanceTravelled = 0;
foreach (var targetWaypoint in programInput)
{
    var distanceTravelled = 1;
    currentIndex = (currentIndex + 1) % 6;

    var currentWaypoint = pattern[currentIndex];
    while (currentWaypoint != targetWaypoint)
    {
        distanceTravelled++;
        currentIndex = (currentIndex + 1) % 6;
        currentWaypoint = pattern[currentIndex];
    }

    totalDistanceTravelled += distanceTravelled;

    // Console.WriteLine($"{targetWaypoint}: {distanceTravelled}");
}

Console.WriteLine(totalDistanceTravelled);

