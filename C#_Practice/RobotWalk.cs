/*
using System;
using System.IO;
using System.Linq;
using static System.Console;

class Program
{
    static void Main()
    {
        RobotWalk();
    }

    static void RobotWalk()
    {
        string input = In.ReadToEnd();

        //string[] lines = File.ReadAllLines("input.txt");

        string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        string[][] OriginalGrid = lines
            .Select(line => line.ToCharArray().Select(c => c.ToString()).ToArray())
            .ToArray();

        double[][] ProbalityGrid = lines
            .Select(line => line.Select(c => c == 'g' ? 1.0 : 0.0).ToArray())
            .ToArray();
        

        bool ValueChanged;
        int[] dx = {-1, 0, 1, 0};
        int[] dy = {0, -1, 0, 1};

        do {
            ValueChanged = false;
            for(int i=0; i<OriginalGrid.Length; ++i){
                for(int j=0; j<OriginalGrid[0].Length; ++j){
                    if (OriginalGrid[i][j] != ".") continue;

                    double sumNeighbors = 0.0;
                    int NumOfneighbors = 0;

                    for (int k = 0; k<4; ++k){
                        int ni = i + dx[k];
                        int nj = j + dy[k];

                        if (0<=ni && ni<OriginalGrid.Length && 0<=nj && nj<OriginalGrid[0].Length){
                            sumNeighbors += ProbalityGrid[ni][nj];
                            NumOfneighbors++;
                        } 
                    }

                    double possibleProb = sumNeighbors / NumOfneighbors;
                    double difference = Math.Abs(ProbalityGrid[i][j] - possibleProb);

                    if (difference > 0.0000001){
                        ValueChanged = true;
                        ProbalityGrid[i][j] = possibleProb;}
                }
            }
        } while(ValueChanged);

        Write(ProbalityGrid[0][0].ToString("0.000"));
    }
}
*/

