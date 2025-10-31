/*
using System;
class Program
{
    static void Main()
    {
        string input = Console.In.ReadToEnd();
        char[,,] array3D = new char[4, 4, 4];

        string[] layers = input.Split(new string[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < 4; i++)
        {
            string[] rows = layers[i].Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < 4; j++)
            {
                char[] row = rows[j].ToCharArray();
                for (int k = 0; k < 4; k++)
                {
                    array3D[i, j, k] = row[k];
                }
            }
        }

        var results = checkWhoWins(array3D);

        if (results.ifExists)
        {
            for (int x = 0; x < 4; ++x)
            {
                if (x > 0) Console.WriteLine();
                for (int y = 0; y < 4; ++y)
                {
                    for (int z = 0; z < 4; ++z)
                    {
                        Console.Write(results.array[x, y, z]);
                    }
                    Console.WriteLine();
                }
            }
        }
        else
        {
            Console.WriteLine("no winner");
        }
    }

    static (bool ifExists, char[,,] array) checkWhoWins(char[,,] givenGrid)
    {
        int[][] directions = new int[][]
        {
            new int[] { 1, 0, 0 }, new int[] { 0, 1, 0 }, new int[] { 0, 0, 1 }, 
            new int[] { -1, 0, 0 }, new int[] { 0, -1, 0 }, new int[] { 0, 0, -1 }, 
            new int[] { 1, 1, 0 }, new int[] { 1, 0, 1 }, new int[] { 0, 1, 1 }, 
            new int[] {-1, -1, 0}, new int[] {-1, 1, 0}, new int[] { 1, -1, 0 },
            new int[] { -1, 0, -1 }, new int[] { -1, 0, 1 }, new int[] { 1, 0, -1 },
            new int[] { 0, -1, -1 }, new int[] { 0, -1, 1 }, new int[] { 0, 1, -1 },
            new int[] { 1, 1, 1 }, new int[] { -1, 1, 1 }, new int[] { 1, -1, 1 }, new int[] { 1, 1, -1 },
            new int[] { -1, -1, 1 }, new int[] { 1, -1, -1 }, new int[] { -1, -1, -1 }, new int[] { -1, 1, -1 }
        };

        for (int x = 0; x < 4; ++x)
        {
            for (int y = 0; y < 4; ++y)
            {
                for (int z = 0; z < 4; ++z)
                {
                    if (givenGrid[x, y, z] == '.') continue;

                    char currentCell = givenGrid[x, y, z];

                    foreach (var dir in directions)
                    {
                        int dx = dir[0], dy = dir[1], dz = dir[2];

                        bool ifWin = true;
                        int[] keepPositionsX = new int[4];
                        int[] keepPositionsY = new int[4];
                        int[] keepPositionsZ = new int[4];

                        for (int i = 0; i < 4; ++i)
                        {
                            int nx = x + i * dx, ny = y + i * dy, nz = z + i * dz;

                            if (nx < 0 || nx > 3 || ny < 0 || ny > 3 || nz < 0 || nz > 3 || givenGrid[nx, ny, nz] != currentCell)
                            {
                                ifWin = false;
                                break;
                            }
                            keepPositionsX[i] = nx;
                            keepPositionsY[i] = ny;
                            keepPositionsZ[i] = nz;
                        }

                        if (ifWin)
                        {
                            char[,,] gridClone = (char[,,])givenGrid.Clone();
                            for (int i = 0; i < 4; i++)
                            {
                                gridClone[keepPositionsX[i], keepPositionsY[i], keepPositionsZ[i]] = char.ToUpper(currentCell);
                            }
                            return (true, gridClone);
                        }
                    }
                }
            }
        }

        return (false, givenGrid); 
    }
}
*/
