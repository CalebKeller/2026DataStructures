/*
    Answers

    A1. 
    A spanning tree is a tree formed from a weighted graph that has no cycles,
    is in contact with every vertex, and has 1 less edge than the
    number of vertexes (V-1).
    A minimum spanning tree is the spanning tree with the lowest amouont of
    total weight.

    A2.
    This graph has to have 5 edges, which is one less than the total number of vertices.
    The reasons why MSTs have V-1 edges is to avoid a cycle and have no unnecessary connections
    (unnecessary connections would be inefficient and costly).

    A3.     K = 1,000
        | Step | Towns already Connected | Cheapest edge leaving them | Cost | Running Total |
        | 1    |  0                      | 0-1 (7)                    | 7K   |  $7,000       |
        | 2    |  0, 1                   | 0-2 (9)                    | 9K   |  $16,000      |
        | 3    |  0, 1, 2                | 2-3 (5)                    | 5K   |  $21,000      |
        | 4    |  0, 1, 2, 3             | 3-4 (10)                   | 10K  |  $31,000      |
        | 5    |  0, 1, 2, 3, 4          | 4-5 (25)                   | 25K  |  $56,000      |

        Edges: 0-1 (7), 0-2 (9), 2-3 (5), 3-4 (10), 4-5 (25)
        Total: $56,000

    A4.     K = 1,000
        | Step | Towns already Connected | Cheapest edge leaving them | Cost | Running Total |
        | 1    |  5                      | 5-1 (20)                   | 20K  |  $20,000      |
        | 2    |  5, 1                   | 1-0 (7)                    | 7K   |  $27,000      |
        | 3    |  5, 1, 0                | 0-2 (9)                    | 9K   |  $36,000      |
        | 4    |  5, 1, 0, 2             | 2-3 (5)                    | 5K   |  $41,000      |
        | 5    |  5, 1, 0, 2, 3          | 3-4 (10)                   | 10K  |  $51,000      |

        Edges: 5-1 (20), 1-0 (7), 0-2 (5=9), 2-3 (5), 3-4 (10)
        Total: $51,000

        The edges are added in a different order and the cost is not the same. The first and cheapest
        edges are chosen, which may differ when it comes to a different starting point. A3's MST chose
        4-5 (Moroni to Gunnison), but since A2's starting point was Gunnison, it chose Gunnison to Manti
        (5-1) which was the cheaper of the first two choices.

     A5. Prim's algorithm uses a priority queue because it needs to find the cheapest (lowest value)
     vertexes between numbers. Without a prioroty queue, Prim's algorithm would have to manually compare 
     more values of the weights between vertexes, thus slowing the process.

     A6. A3's MST's cable goes from Ephraim to Spring City to Mt. Pleasant to Moroni (0-2-3-4) and 
     costs $24,000. The MST doesn't give the cheapest route between two towns, because the goal is
     to find a cheaper total cost that connects every vertex, not just one cheapest connection between 
     two towns.


*/

using HW_10.Logic;

public static class Program
{
    public static void Main(string[] args)
    {
        WeightedGraph cityCables = new WeightedGraph();
        cityCables.AddEdge(0, 1, 7);
        cityCables.AddEdge(0, 2, 9);
        cityCables.AddEdge(0, 3, 14);
        cityCables.AddEdge(0, 4, 12);
        cityCables.AddEdge(3, 4, 10);
        cityCables.AddEdge(1, 4, 15);
        cityCables.AddEdge(1, 5, 20);
        cityCables.AddEdge(2, 3, 5);
        cityCables.AddEdge(2, 4, 13);
        cityCables.AddEdge(4, 5, 25);

        Console.WriteLine(cityCables.Print());
    }
}

