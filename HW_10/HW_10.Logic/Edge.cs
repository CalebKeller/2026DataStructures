namespace HW_10.Logic;

public class Edge
{
    public int To {get; init;}
    public int Weight {get; init;}
    public Edge(int to, int weight) { To = to; Weight = weight; }
}
