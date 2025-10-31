using System;

public static class Leet3151{
    public static bool LeetSolution(IEnumerable<int> nums){
        var numList = new List<int>(nums);
        for (int i = 0; i < numList.Count - 1; ++i){
            if (((numList[i] * numList[i + 1]) & 1) != 0 || ((numList[i] + numList[i + 1]) & 1) != 1){
                return false;
            }
        }
        return true;
    }
}