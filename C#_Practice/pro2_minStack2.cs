// using System;
// using Gtk;

// public class MinStack<T> where T : IComparable<T>
// {
//     private class Node
//     {
//         public T value;
//         public T min;
//         public Node? next;

//         public Node(T value, T min, Node? next)
//         {
//             this.value = value;
//             this.min = min;
//             this.next = next;
//         }
//     }
//     private Node? top = null;
//     private int _size = 0;
//     public MinStack() { }
//     public int size
//     {
//         get
//         {
//             return _size;
//         }
//     }

//     public void push(T val)
//     {
//         if (top == null)
//         {
//             top = new Node(val, val, null);
//         }
//         else
//         {
//             T currMin = top.min;
//             T newMin = (val.CompareTo(currMin) < 0) ? val : currMin;
//             top = new Node(val, newMin, top);
//         }
//         _size++;
//     }

//     public T pop()
//     {
//         if (top == null)
//         {
//             throw new InvalidOperationException();
//         }
//         T val = top.value;
//         top = top.next;

//         _size--;
//         return val;

//     }

//     public T min()
//     {
//         if (top == null)
//         {
//             throw new InvalidOperationException();
//         }
//         return top.min;
//     }


// }