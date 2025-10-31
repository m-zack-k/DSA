// using System;

// public class MinStack<T> where T : IComparable<T>
// {
//     private class Node
//     {
//         public T value;
//         public T minSoFar;
//         public Node? next;

//         public Node(T value, T minSofar, Node? next)
//         {
//             this.value = value;
//             this.minSoFar = minSoFar;
//             this.next = next;
//         }
//     }

//         private Node? topNode = null;
//         private int _size = 0;

//         public MinStack() { }

//         public int size
//         {
//             get { return _size; }
//         }

//         public void push(T val)
//         {
//             if (topNode == null)
//             {
//                 topNode = new Node(val, val, null);
//             }
//             else
//             {
//                 T currentMin = topNode.minSoFar;
//                 T newMin = val.CompareTo(currentMin) < 0 ? val : currentMin;
//                 topNode = new Node(val, newMin, topNode);
//             }
//             _size++;
//         }

//         public T pop()
//         {
//             if (topNode == null)
//             {
//                 throw new InvalidOperationException();
//             }
//             T val = topNode.value;
//             topNode = topNode.next;
//             _size--;
//             return val;
//         }

//         public T min()
//         {
//             if (topNode == null)
//             {
//                 throw new InvalidOperationException();
//             }
//             T val = topNode.minSoFar;
//             return val;
//         }
//     }