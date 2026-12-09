namespace DataProcesses.Logic;

public class AVL_Int_Node
{
    public int Value { get; private set; }
    public AVL_Int_Node LeftChild { get; set; }
    public AVL_Int_Node RightChild { get; set; }
    public int Height { get; set; }

    public AVL_Int_Node(int value = 0)
    {
        Value = value;
        Height = 1;
    }

    public void UpdateValue(int newValue)
    {
        Value = newValue;
    }
}
