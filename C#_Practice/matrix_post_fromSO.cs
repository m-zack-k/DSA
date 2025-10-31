
/*using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        MatrixCalc();
    }

    static void MatrixCalc()
    {
        List<string> allLines = new List<string>();
        string? line;
        while ((line = Console.ReadLine()) != null)
        {
        allLines.Add(line);
        }
        string[] firstLine = allLines[0].Split();
        int n = int.Parse(firstLine[0]);
        int m = int.Parse(firstLine[1]);

        List<string> chunks = new List<string>();
        string current = "";
        for (int i = 1; i < allLines.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(allLines[i]))
            {
                if (!string.IsNullOrWhiteSpace(current))
                {
                    chunks.Add(current.Trim());
                    current = "";
                }
            }
            else
            {
                current += allLines[i] + "\n";
            }
        }
        if (!string.IsNullOrWhiteSpace(current)) chunks.Add(current.Trim());

        string[] postfix = chunks[^1].Split();
        chunks.RemoveAt(chunks.Count - 1);

        Matrix[] matrices = new Matrix[m];
        for (int i = 0; i < m; i++)
        {
            matrices[i] = new Matrix(n);
            matrices[i].Read(chunks[i]);
        }

        Stack<Matrix> stack = new Stack<Matrix>();
        foreach (string token in postfix)
        {
            if (int.TryParse(token, out int index))
            {
                stack.Push(matrices[index - 1]);
            }
            else
            {
                Matrix b = stack.Pop();
                Matrix a = stack.Pop();
                Matrix result = token switch
                {
                    "+" => a.Add(b),
                    "-" => a.Subtract(b),
                    "*" => a.Multiply(b),
                    _ => throw new Exception($"Unknown operator: {token}")
                };
                stack.Push(result);
            }
        }

        Matrix final = stack.Pop();
        final.Write();
    }
}

class Matrix
{
    private int size;
    private int[,] data;

    public Matrix(int n)
    {
        size = n;
        data = new int[n, n];
    }

    public void Read(string input)
    {
        string[] rows = input.Split('\n');
        for (int i = 0; i < size; ++i)
        {
            var values = rows[i].Trim().Split().Select(int.Parse).ToArray();
            for (int j = 0; j < size; ++j)
            {
                data[i, j] = values[j];
            }
        }
    }

    public void Write()
    {
        for (int i = 0; i < size; ++i)
        {
            Console.WriteLine(string.Join(" ", Enumerable.Range(0, size).Select(j => data[i, j])));
        }
    }

    public Matrix Add(Matrix b)
    {
        Matrix result = new Matrix(size);
        for (int i = 0; i < size; ++i)
            for (int j = 0; j < size; ++j)
                result.data[i, j] = data[i, j] + b.data[i, j];
        return result;
    }

    public Matrix Subtract(Matrix b)
    {
        Matrix result = new Matrix(size);
        for (int i = 0; i < size; ++i)
            for (int j = 0; j < size; ++j)
                result.data[i, j] = data[i, j] - b.data[i, j];
        return result;
    }

    public Matrix Multiply(Matrix b)
    {
        Matrix result = new Matrix(size);
        for (int i = 0; i < size; ++i)
            for (int j = 0; j < size; ++j)
                for (int k = 0; k < size; ++k)
                    result.data[i, j] += data[i, k] * b.data[k, j];
        return result;
    }
}
*/