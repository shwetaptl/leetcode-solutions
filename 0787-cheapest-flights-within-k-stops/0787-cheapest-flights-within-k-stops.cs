public class Solution {
    public int FindCheapestPrice(int n, int[][] flights, int src, int dst, int k) {
        List<(int,int)>[] graph = new List<(int,int)>[n];
        for(int i =0; i<n; i++)
        {
            graph[i] = new List<(int,int)>();
        }
        foreach(var flight in flights)
        {
            graph[flight[0]].Add((flight[1], flight[2]));
        }

        int[] best = new int[n];
        Array.Fill(best, int.MaxValue);
        best[src] = 0;

        var queue = new Queue<(int city , int price)>();
        queue.Enqueue((src,0));
        int noOfFlights = 0;

        while(queue.Count > 0 && noOfFlights <= k)
        {
            int levelCount = queue.Count;
            for(int i = 0 ; i < levelCount ; i++)
            {
                var (city, price) = queue.Dequeue();
                foreach(var (c,p) in graph[city])
                {
                    int newPrice = price + p;
                    if(newPrice < best[c])
                    {
                        best[c] = newPrice;
                        queue.Enqueue((c,newPrice));
                    }
                }
            }
            noOfFlights++;
        }
        return best[dst] == int.MaxValue ? -1 : best[dst];

    }
}