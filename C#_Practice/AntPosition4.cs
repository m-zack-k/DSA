/*
using Sytem;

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
            long times = Math.Min(row, maxNumInCycle - num);
            for (int i = 0; i < times; i++){
                column++;
                maxNumInCycle--;
            }
            times = Math.Min(column, maxNumInCycle - num);
            for (int i = 0; i < times; i++){
                row--;
                maxNumInCycle--;
            }
            column--;
            maxNumInCycle--;
            times = Math.Min(column, maxNumInCycle - num);
            for (int i = 0; i < times; i++){
                row++;
                maxNumInCycle--;
            }
            times = Math.Min(row, maxNumInCycle - num);
            for (int i = 0; i < times; i++){
                column--;
                maxNumInCycle--;
            }
        }
        return (row, column);
    }

}
*/