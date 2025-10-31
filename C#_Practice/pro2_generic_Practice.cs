// using System;

// public class FixedStack<T>{
//     T[] a;
//     int num;

//     public FixedStack(int maxSize){
//         a = new T[maxSize];
//     }

//     public void push(T val){
//         a[num] = val;
//         num += 1;
//     }

//     public T pop(){
//         num -= 1;
//         T ret = a[num];
//         return ret;
//     }
// }

// public class IntStack{
//     int[] a;
//     protected int n;

//     public IntStack(int limit){
//         a = new int[limit];
//     }

//     public int count => n;

//     public virtual void push(int i){
//         a[n++] = i;
//     }

//     public virtual int pop() => a[--n];

//     public int this[int i] => a[n -1 -i];

//     public static bool operator ! (IntStack s) =>
//         s.count == 0;
// }

// class AvgStack : IntStack {
//     int sum;

//     public AvgStack(int limit) : base(limit) { }
//     public AvgStack() : this(20) {}

//     public override void push(int i){
//         base.push(i);
//         sum += i;
//     }

//     public override int pop(){
//         int i = base.pop();
//         sum -= i;
//         return i;
//     }

//     public double avg => (double) sum / n;
// }