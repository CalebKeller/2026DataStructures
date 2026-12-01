namespace HW_10.Logic;

public class MstEdge
{
    public int From {get; init;}
    public int To {get; init;}
    public int Weight {get; init;}
    public MstEdge(int from, int to, int weight) { From = from; To = to; Weight = weight; }
}
