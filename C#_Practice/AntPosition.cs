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
        long count, row, column;
        count = row = column = 0;
        while (count < num - 1) {
            row++;
            count++;
            for (int i = 0; i < row; i++){
                column++;
                count++;
            }
            for (int i = 0; i < column; i++){
                row--;
                count++;
            }
            column++;
            count++;
            for (int i = 0; i < column; i++){
                row++;
                count++;
            }
            for (int i = 0; i < row; i++){
                column--;
                count++;
            }
        }
        return (row, column);
    }

}
*/
