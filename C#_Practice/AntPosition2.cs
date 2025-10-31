/*
using System;
class Program
{
    static void Main()
    {
        long input = long.Parse(Console.ReadLine());
        (long row, long column) = PositionOfAnt(input);
        Console.WriteLine($"{row} {column}");
    }

    static (long, long) PositionOfAnt(long num){
        long cycleNumber = (long)Math.Ceiling((1 + Math.Sqrt(num))/2);
        Console.WriteLine(cycleNumber);
        Console.WriteLine();
        long column = 0;
        long row = 2 * cycleNumber - 2;
        long maxNumInCycle = 4 * cycleNumber * cycleNumber - 4*cycleNumber + 1;
        Console.WriteLine(maxNumInCycle);
        while (maxNumInCycle > num) {
            for (int i = 0; i < row; i++){
                column++;
                maxNumInCycle--;
                Console.WriteLine(maxNumInCycle);
            }
            for (int i = 0; i < column; i++){
                row--;
                maxNumInCycle--;
                Console.WriteLine(maxNumInCycle);
            }
            column--;
            maxNumInCycle--;
            Console.WriteLine(maxNumInCycle);
            for (int i = 0; i < column; i++){
                row++;
                maxNumInCycle--;
                Console.WriteLine(maxNumInCycle);
            }
            for (int i = 0; i < row; i++){
                column--;
                maxNumInCycle--;
                Console.WriteLine(maxNumInCycle);
            }
        }
        return (row, column);
    }

}
*/