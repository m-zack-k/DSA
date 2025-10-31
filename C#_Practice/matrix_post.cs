/*
using static System.Console;
using System.Collections.Generic;

class Program{
    static void Main(){
        MatrixCalc();
    }

    static void MatrixCalc(){
        string[] firstline = ReadLine().Split(' ');
        int n = int.Parse(firstline[0]);
        int m = int.Parse(firstline[1]);

        string restOfLines = In.ReadToEnd();

        string[] lines = restOfLines.Split(new string[] { "\r\n\r\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
        Stack<object> stack = new Stack<object>();
        object[] Matrices = new object[m];
        for (int i = 0; i<m; ++i){
            Matrices[i] = new Matrix(n);
            string matrixLines = string.Join("\n", lines, i * n, n);
            ((Matrix)Matrices[i]).read(matrixLines);
        }
        string[] calculationLine = lines[m].Split();

        for (int i = 0; i < calculationLine.Length; ++i){
            if (Char.IsNumber(Convert.ToChar(calculationLine[i]))){
                stack.Push(Matrices[i - 1]);
            }
            else {
                Matrix matrix2 = (Matrix)stack.Pop();
                Matrix matrix1 = (Matrix)stack.Pop();
                char operator_ = Convert.ToChar(calculationLine[i]);
                if (operator_ == '+'){
                    stack.Push(matrix2.add(matrix1));
                }
                else if (operator_ == '-'){
                    stack.Push(matrix2.substract(matrix1));
                }
                else if (operator_ == '*'){
                    stack.Push(matrix2.multiply(matrix1));
                }

            }
        }
        Matrix resultMatrix = (Matrix)stack.Pop();
        resultMatrix.write();
    }
}

class Matrix {
    int size;
    int[,] a;
    
    public Matrix(int n) {
        size = n;
        a = new int[n, n];
    }
    
    public void read(string s) {
        string[] rows = s.Trim().Split('\n');
    for (int i = 0; i < size; ++i) {
        string[] words = rows[i].Trim().Split();
        for (int j = 0; j < size; ++j)
            a[i, j] = int.Parse(words[j]);
    }
    }

    public void write(){
        for (int i = 0; i < size; ++i){
            WriteLine(string.Join(" ", Enumerable.Range(0, size).Select(j => a[i, j])));
        }
    }

    public int[, ] add(Matrix b){
        int[,] c = new int[size, size];
        for (int i = 0 ; i < size ; ++i) {
           
            for (int j = 0 ; j < size ; ++j){
                c[i, j] = a[i,j] + b.a[i, j];
            }
        }
        return c;
    } 
    public int[, ] substract(Matrix b){
        int[,] c = new int[size, size];
        for (int i = 0 ; i < size ; ++i) {
           
            for (int j = 0 ; j < size ; ++j){
                c[i, j] = a[i,j] - b.a[i, j];
            }
        }
        return c;
    } 

    public int[, ] multiply(Matrix b){
        int[,] c = new int[size, size];
        for (int i = 0 ; i < size ; ++i) {
           
            for (int j = 0 ; j < size ; ++j){
                int total = 0;
                for (int k =0; k < size; ++k){
                    total += a[i,k]*b.a[k,j]; 
                }
                c[i,j] = total;
            }
        }
        return c;
    } 

    public void print() {
        for (int i = 0 ; i < size ; ++i) {
            for (int j = 0 ; j < size ; ++j)
                Write($"{a[i, j]} ");
            WriteLine();
        }
    }
}
*/