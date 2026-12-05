Console.WriteLine("Advent of Code 2026 - Day 1");

var idCountDict = new Dictionary<int, int>();

string[] lines = File.ReadAllLines("./input_1.txt");
// string[] lines = File.ReadAllLines("./input_test_1.txt");
foreach (string line in lines)
{
    var id = int.Parse(line);
    if (idCountDict.ContainsKey(id))
        idCountDict[id]++;
    else
        idCountDict[id] = 1;
}

var topThreeIDs = new List<int>();
var leastThreeIDs = new List<int>();
foreach (var (id, count) in idCountDict)
{
    // Console.WriteLine($"{id}: {count}");

    if (topThreeIDs.Count < 3)
    {
        topThreeIDs.Add(id);
    }
    else
    {
        // always remove the one with the least number
        topThreeIDs.Sort((a, b) => { return idCountDict[a] > idCountDict[b] ? 1 : -1; });

        foreach (var topID in topThreeIDs)
        {
            var targetCount = idCountDict[topID];
            if (count > targetCount)
            {
                topThreeIDs.Remove(topID);
                topThreeIDs.Add(id);
                break;
            }
        }
    }

    if (leastThreeIDs.Count < 3)
    {
        leastThreeIDs.Add(id);
    }
    else
    {
        // always remove the one with the largest number
        leastThreeIDs.Sort((a, b) => { return idCountDict[a] < idCountDict[b] ? 1 : -1; });

        foreach (var leastID in leastThreeIDs)
        {
            var targetCount = idCountDict[leastID];
            if (count < targetCount)
            {
                leastThreeIDs.Remove(leastID);
                leastThreeIDs.Add(id);
                break;
            }
        }
    }
}

foreach (var id in topThreeIDs)
    Console.WriteLine(id);

Console.WriteLine(topThreeIDs[0] * topThreeIDs[1] * topThreeIDs[2]);

foreach (var id in leastThreeIDs)
    Console.WriteLine(id);

Console.WriteLine(leastThreeIDs[0] * leastThreeIDs[1] * leastThreeIDs[2]);
