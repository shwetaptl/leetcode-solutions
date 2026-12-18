public class Solution {
    public int SingleNumber(int[] nums) {
        int result = 0;

        for (int bit = 0; bit < 32; bit++)                 // every bit position
        {
            int count = 0;
            foreach (int num in nums)
                count += (num >> bit) & 1;                 // is this bit ON in num? (trick 4)

            if (count % 3 != 0)                            // the triples cancel; the leftover is the single's bit
                result |= 1 << bit;                        // turn that bit ON in the result (trick 5)
        }
        return result;
    }
}
//Time is O(32 × n) = O(n): 32 bit positions, each scanning the array once. Space is O(1): a few variables


// Count each number in a dictionary and return the one with count 1: O(n) time, but O(n) space.
// The XOR trick from Single Number doesn't work here: three copies give x ^ x ^ x = x, so they don't cancel