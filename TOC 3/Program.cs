using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var nfa = new Dictionary<string, Dictionary<char, List<string>>>()
        {
            { "q0", new Dictionary<char, List<string>> {
                { '0', new List<string> { "q0", "q1" } },
                { '1', new List<string> { "q1" } }
            }},
            { "q1", new Dictionary<char, List<string>> {
                { '1', new List<string> { "q0", "q1" } }
            }}
        };

        var dfaStates = new List<HashSet<string>>();
        var dfaTransitions = new Dictionary<string, Dictionary<char, string>>();

        var start = new HashSet<string> { "q0" };
        dfaStates.Add(start);

        var queue = new Queue<HashSet<string>>();
        queue.Enqueue(start);

        char[] inputs = { '0', '1' };

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            string currentName = SetToString(current);

            if (!dfaTransitions.ContainsKey(currentName))
                dfaTransitions[currentName] = new Dictionary<char, string>();

            foreach (var input in inputs)
            {
                var next = new HashSet<string>();

                foreach (var state in current)
                {
                    if (nfa.ContainsKey(state) && nfa[state].ContainsKey(input))
                    {
                        foreach (var s in nfa[state][input])
                            next.Add(s);
                    }
                }

                string nextName = next.Count == 0 ? "∅" : SetToString(next);
                dfaTransitions[currentName][input] = nextName;

                if (next.Count > 0 && !dfaStates.Any(s => s.SetEquals(next)))
                {
                    dfaStates.Add(next);
                    queue.Enqueue(next);
                }
            }
        }

       
        Console.WriteLine("DFA Transition Table:");
        Console.WriteLine("--------------------------");

        foreach (var state in dfaTransitions)
        {
            Console.WriteLine($"State: {state.Key}");
            foreach (var t in state.Value)
            {
                Console.WriteLine($"  on {t.Key} -> {t.Value}");
            }
        }
    }

    static string SetToString(HashSet<string> set)
    {
        return "{" + string.Join(",", set.OrderBy(x => x)) + "}";
    }
}