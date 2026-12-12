public class Solution {
    public long MaxProduct(int[] nums) {
        var heap = new PriorityQueue<long, long>();

        foreach(long num in nums)
        {
            long priority = Math.Abs(num);

            if(heap.Count < 3)
            {
                heap.Enqueue(num, priority);
            } else if (heap.TryPeek(out _, out long minP) && priority > minP)
            {
                heap.EnqueueDequeue(num, priority);
            }


        }
        List<long> topThree = heap.UnorderedItems
            .OrderByDescending(item => item.Priority)
            .Select(item => item.Element)
            .ToList();
        
        


        
        return Math.Max(topThree[0]*topThree[1]*100000,-topThree[0]*topThree[1]*100000);
        
    }
}