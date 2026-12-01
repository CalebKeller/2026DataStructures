namespace HW_10.Logic;

class Edge
{
    public int To;
    public int Weight;
    public Edge(int to, int weight) { To = to; Weight = weight; }
}


class WeightedGraph
{
    private Dictionary<int, List<Edge>> graph;

    public WeightedGraph()
    {
        graph = new Dictionary<int, List<Edge>>();
    }

    public void AddVertex(int v)
    {
        
    }
    public void AddEdge(int u, int v, int weight)
    {
        
    }
    void Print()
    {
        
    }

}