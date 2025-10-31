/*
using System;
using System.Threading.Tasks.Dataflow;

class Program {
    void print(string s) => Console.WriteLine(s);

    void abc(int n){
        void go(string prefix, int i){
            if (i == n)
                print(prefix);
            else
                foreach (char c in "abc")
                    go(prefix + c, i + 1);
        }

        go("", 0);
    }
    abc(int.Parse(args[0]));
}

*/