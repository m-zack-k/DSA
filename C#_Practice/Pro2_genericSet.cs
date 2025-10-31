// using System;

// class Set<T> where T : IComparable<T>
// {
//     T[] a;
//     int n; //num of elements!

//     public Set()
//     {
//         a = new T[4];
//         n = 0;
//     }

//     public void add(T val)
//     {
//         if (n == a.Length) resize(2*n);

//         if (contains(val)) return;

//         int i = n - 1;
//         while (i >= 0 && a[i].CompareTo(val) > 0)
//         {
//             a[i + 1] = a[i];
//             i--;
//         }
//         a[i + 1] = val;
//         n++;
//     }

//     public bool contains(T val)
//     {
//         int max = n - 1;
//         int min = 0;
//         while (max >= min)
//         {
//             int mid = (max + min) / 2;
//             if (a[mid].CompareTo(val) == 0)
//             {
//                 return true;
//             }
//             else if (a[mid].CompareTo(val) > 0)
//             {
//                 max = mid - 1;
//             }
//             else
//             {
//                 min = mid + 1;
//             }
//         }
//         return false;
//     }

//     public void resize(int size)
//     {
//         T[] newArray = new T[size];
//         for (int i = 0; i < n; ++i) newArray[i] = a[i];
//         a = newArray;
//     }
// }
