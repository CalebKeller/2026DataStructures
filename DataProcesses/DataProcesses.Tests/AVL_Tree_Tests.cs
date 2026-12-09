namespace DataProcesses.Tests;

public class AVL_Int_Tree_Tests
{
    private AVL_Int_Tree defaultAVL_Int_Tree;
    public AVL_Int_Tree_Tests()
    {
        defaultAVL_Int_Tree = new AVL_Int_Tree(50);
    }

    [Fact]
    public void PrintWorks()
    {
        defaultAVL_Int_Tree.Insert(65);
        defaultAVL_Int_Tree.Insert(42);

        Assert.Equal("50, 42, 65", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }

    [Fact]
    public void InsertLeftLeftCase()
    {
        defaultAVL_Int_Tree.Insert(42);
        defaultAVL_Int_Tree.Insert(32);

        Assert.Equal("42, 32, 50", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }
    [Fact]
    public void InsertRightRightCase()
    {
        defaultAVL_Int_Tree.Insert(60);
        defaultAVL_Int_Tree.Insert(70);

        Assert.Equal("60, 50, 70", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }
    [Fact]
    public void InsertLeftRightCase()
    {
        defaultAVL_Int_Tree.Insert(40);
        defaultAVL_Int_Tree.Insert(45);

        Assert.Equal("45, 40, 50", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }
    [Fact]
    public void InsertRightLeftCase()
    {
        defaultAVL_Int_Tree.Insert(70);
        defaultAVL_Int_Tree.Insert(65);

        Assert.Equal("65, 50, 70", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }

    [Fact]
    public void RemoveLeftChild()
    {
        defaultAVL_Int_Tree.Insert(42);
        defaultAVL_Int_Tree.Remove(42);

        Assert.Equal("50", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }

    [Fact]
    public void RemoveRightChild()
    {
        defaultAVL_Int_Tree.Insert(55);
        defaultAVL_Int_Tree.Remove(55);

        Assert.Equal("50", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }

    [Fact]
    public void RemoveRoot()
    {
        defaultAVL_Int_Tree.Insert(42);
        defaultAVL_Int_Tree.Insert(55);
        defaultAVL_Int_Tree.Remove(50);

        Assert.Equal("55, 42", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }

    [Fact]
    public void RemoveWTwoChildren()
    {
        defaultAVL_Int_Tree.Insert(40);
        defaultAVL_Int_Tree.Insert(60);
        defaultAVL_Int_Tree.Insert(30);
        defaultAVL_Int_Tree.Insert(45);
        defaultAVL_Int_Tree.Insert(55);
        defaultAVL_Int_Tree.Insert(65);
        defaultAVL_Int_Tree.Remove(40);

        Assert.Equal("50, 45, 30, 60, 55, 65", defaultAVL_Int_Tree.PrintPreOrder(defaultAVL_Int_Tree.Root));
    }
}