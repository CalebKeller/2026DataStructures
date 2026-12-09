namespace DataProcesses.Logic;

using System;
using System.Collections.Generic;

public class AVL_Node<T> where T : IComparable<T>
{
    public T Value { get; set; }
    public AVL_Node<T> Left { get; set; }
    public AVL_Node<T> Right { get; set; }
    public int Height { get; set; }

    public AVL_Node(T value)
    {
        Value = value;
        Height = 1;
    }
}