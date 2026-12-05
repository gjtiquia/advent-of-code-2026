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
foreach (var (id, count) in idCountDict)
{
    // Console.WriteLine($"{id}: {count}");

    if (topThreeIDs.Count < 3)
    {
        topThreeIDs.Add(id);
        continue;
    }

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

foreach (var id in topThreeIDs)
    Console.WriteLine(id);

Console.WriteLine(topThreeIDs[0] * topThreeIDs[1] * topThreeIDs[2]);
