public class Solution {
    public int SingleNumber(int[] nums) {
        int result = 0;                 // x ^ 0 = x, so start from 0
        foreach (int num in nums)
            result ^= num;              // each pair cancels (x ^ x = 0)
        return result;                  // only the single number remains
    }
}
//O(n) - time and O(1) - space

// "Count each number in a dictionary and return the one with count 1: O(n) time, but O(n) space.
// Or sort, then check neighbors in pairs: O(n log n) time.
// Neither gives O(n) time and O(1) space."