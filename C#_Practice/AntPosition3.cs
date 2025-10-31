/*using System;
class Program
{
    static void Main()
    {
        long input, row, column;
        string line;
        while ((line = Console.ReadLine()) != null){
        input = Int64.Parse(line.Replace("_", ""));
        (row, column) = PositionOfAnt(input);
        Console.WriteLine($"{row} {column}");
        }
    }

    static (long, long) PositionOfAnt(long num){
        long cycleNumber = (long)Math.Ceiling((1 + Math.Sqrt(num))/2);
        long column = 0;
        long row = 2 * cycleNumber - 2;
        long maxNumInCycle = 4 * cycleNumber * cycleNumber - 4*cycleNumber + 1;
        while (maxNumInCycle > num) {
            for (int i = 0; i < row; i++){
                if (maxNumInCycle <= num) break;
                column++;
                maxNumInCycle--;
            }
            if (maxNumInCycle <= num) break;
            for (int i = 0; i < column; i++){
                if (maxNumInCycle <= num) break;
                row--;
                maxNumInCycle--;
            }
            if (maxNumInCycle <= num) break;
            column--;
            maxNumInCycle--;
            for (int i = 0; i < column; i++){
                if (maxNumInCycle <= num) break;
                row++;
                maxNumInCycle--;
            }
            if (maxNumInCycle <= num) break;
            for (int i = 0; i < row; i++){
                if (maxNumInCycle <= num) break;
                column--;
                maxNumInCycle--;
            }
            if (maxNumInCycle <= num) break;
        }
        return (row, column);
    }

}
*/