public class Solution {
    public int MissingNumber(int[] nums) {
        int result = nums.Length;                  // start with n (the range's last number)
        for (int i = 0; i < nums.Length; i++)
            result ^= i ^ nums[i];                 // add the index (range) and the value (array)
        return result;                             // everything paired up and cancelled except the missing one
    }
}
//"Time is O(n): one pass. Space is O(1): one variable."

//Brute force
// "Sort, then find the first position where nums[i] != i: O(n log n).
// Or put everything in a HashSet and check 0..n for the one that's missing: O(n) time, but O(n) space."