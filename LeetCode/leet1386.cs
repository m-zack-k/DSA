public class Solution
{
    public int MaxNumberOfFamilies(int n, int[][] reservedSeats)
    {
        Dictionary<int, int> rowToSeats = new Dictionary<int, int>();

        foreach (var seat in reservedSeats)
        {
            int row = seat[0];
            int col = seat[1];

            if (col >= 2 && col <= 9)
            {
                if (!rowToSeats.ContainsKey(row))
                {
                    rowToSeats[row] = 0;
                }
                rowToSeats[row] |= (1 << col);
            }
        }

        int totalFamilies = (n - rowToSeats.Count) * 2;
        // Left (cols 2,3,4,5):   (1<<2)|(1<<3)|(1<<4)|(1<<5) = 4 + 8 + 16 + 32 = 60
        // Right (cols 6,7,8,9):  (1<<6)|(1<<7)|(1<<8)|(1<<9) = 64 + 128 + 256 + 512 = 960
        // Middle (cols 4,5,6,7): (1<<4)|(1<<5)|(1<<6)|(1<<7) = 16 + 32 + 64 + 128 = 240

        foreach (var mask in rowToSeats.Values)
        {
            bool leftFree = (mask & 60) == 0;
            bool rightFree = (mask & 960) == 0;
            bool middleFree = (mask & 240) == 0;

            if (leftFree && rightFree)
            {
                totalFamilies += 2;
            }
            else if (leftFree || rightFree || middleFree)
            {
                totalFamilies += 1;
            }
        }

        return totalFamilies;
    }
}