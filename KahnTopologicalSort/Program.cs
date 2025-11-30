var tests = new[]
      {
            new Dictionary<string, List<string>>
            {
                ["CSC300"] = ["CSC100", "CSC200"],
                ["CSC200"] = ["CSC100"],
                ["CSC100"] = []
            },
            new Dictionary<string, List<string>>
            {
                ["A"] = ["B"],
                ["B"] = ["A"]  // cycle
            },
            new Dictionary<string, List<string>>
            {
                ["MATH101"] = [],
                ["CS102"] = ["MATH101"],
                ["CS201"] = ["CS102"]
            }
        };

string[] expected = ["CSC100,CSC200,CSC300", "null", "MATH101,CS102,CS201"];

for (var i = 0; i < tests.Length; i++)
{
    var order = CourseScheduler.TopologicalSort(tests[i]);
    var result = order == null ? "null" : string.Join(",", order);
    
    Console.WriteLine($"Test {i + 1}: {result}");
}

public class CourseScheduler
{
    public static string[] TopologicalSort(Dictionary<string, List<string>> prerequisites)
    {
        // Build graph and indegree map
        var graph = new Dictionary<string, List<string>>();
        var indegree = new Dictionary<string, int>();

        // Initialize
        foreach (var kvp in prerequisites)
        {
            var course = kvp.Key;
            graph[course] = kvp.Value ?? [];

            if (!indegree.ContainsKey(course))
                indegree[course] = 0;

            foreach (var pre in kvp.Value!)
            {
                if (!graph.ContainsKey(pre))
                    graph[pre] = new List<string>();
                if (!indegree.ContainsKey(pre))
                    indegree[pre] = 0;
            }
        }

        // Build reverse graph and indegree
        foreach (var kvp in graph)
        {
            foreach (var pre in kvp.Value)
            {
                indegree[pre]++;  // incoming edge to pre
            }
        }

        // BFS: start with nodes with indegree 0
        var queue = new Queue<string>();
        foreach (var kvp in indegree)
        {
            if (kvp.Value == 0)
                queue.Enqueue(kvp.Key);
        }

        var result = new List<string>();

        while (queue.Count > 0)
        {
            var course = queue.Dequeue();
            result.Add(course);

            if (!graph.ContainsKey(course)) continue;

            foreach (var neighbor in graph[course])
            {
                indegree[neighbor]--;
                if (indegree[neighbor] == 0)
                    queue.Enqueue(neighbor);
            }
        }

        // If we processed all courses → valid order
        if (result.Count == graph.Count)
            return result.ToArray();
        else
            return null!; // cycle exists
    }
}