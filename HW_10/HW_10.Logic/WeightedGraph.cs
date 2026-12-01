namespace HW_10.Logic;

public class WeightedGraph
{
    private Dictionary<int, List<Edge>> undirectedGraph;

    public WeightedGraph()
    {
        undirectedGraph = new Dictionary<int, List<Edge>>();
    }

    public void AddVertex(int v)
    {
        if(undirectedGraph.ContainsKey(v)) return;
        undirectedGraph.Add(v, new List<Edge>());
    }
    public void AddEdge(int u, int v, int weight)
    {
        Edge edgeVtoU = new Edge(u, weight);
        Edge edgeUtoV = new Edge(v, weight);
        if (u == v) return;
        if (!undirectedGraph.ContainsKey(u)) AddVertex(u);
        if (!undirectedGraph.ContainsKey(v)) AddVertex(v);
        if (undirectedGraph[u].Contains(edgeUtoV) || undirectedGraph[v].Contains(edgeVtoU)) return;
        undirectedGraph[v].Add(edgeVtoU);
        undirectedGraph[u].Add(edgeUtoV);

    }
    public string Print()
    {
        List<int> keys = new(undirectedGraph.Keys);
        keys.Sort();
        string text = string.Empty;
        foreach (int k in keys)
        {
            text += $" {k} -> [";
            foreach (Edge edge in undirectedGraph[k])
            {
                text += $" {edge.To}({edge.Weight})";
                if(undirectedGraph[k].Count-1 != undirectedGraph[k].LastIndexOf(edge))
                {
                    text += ",";
                }
                else
                {
                    text += " ";
                }
            }
            text += "]\n";
        }
        return text;
    }
    public List<MstEdge> Prim(int start)
    {
        
        
        return new List<MstEdge>();
    }

}