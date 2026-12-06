Console.WriteLine("Advent of Code 2026 - Day 2");

// var programInput = File.ReadAllLines("./input_test_1.txt")[0];
// var programInput = File.ReadAllLines("./input_test_2.txt")[0];
// var programInput = File.ReadAllLines("./input_test_3.txt")[0];
// var programInput = File.ReadAllLines("./input_test_4.txt")[0];
var programInput = File.ReadAllLines("./input_1.txt")[0];

// var programInput = "rybryb";
// var programInput = "vrvbvg";
// var programInput = "groovyyoyo";
// var programInput = "roygbvroygbvroygbv";

static int GetTotalDistanceTravelled(string program)
{
    var pattern = "roygbv";

    var currentIndex = 0;
    var totalDistanceTravelled = 0;
    foreach (var targetWaypoint in program)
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

    return totalDistanceTravelled;
}

static string RearrangedProgram(string program)
{
    // Console.WriteLine(program);

    // var pattern = "roygbv";
    var sortingOrder = "oygbvr".ToList();

    var programList = program.ToList();
    programList.Sort((a, b) =>
    {
        var aPriority = sortingOrder.FindIndex(x => x == a);
        var bPriority = sortingOrder.FindIndex(x => x == b);

        // Console.WriteLine($"{a}: {aPriority}");
        // Console.WriteLine($"{b}: {bPriority}");

        if (aPriority > bPriority)
            return -1;

        if (aPriority < bPriority)
            return 1;

        return 0;
    });

    var rearrangedProgram = string.Join("", programList);
    // Console.WriteLine(rearrangedProgram);

    return rearrangedProgram;
}

var originalDistanceTravelled = GetTotalDistanceTravelled(programInput);
Console.WriteLine("Part 1: " + originalDistanceTravelled);

var rearrangedProgram = RearrangedProgram(programInput);
var newDistanceTravelled = GetTotalDistanceTravelled(rearrangedProgram);
Console.WriteLine("Part 2: " + newDistanceTravelled);

