public class Solution {
    public int ReverseBits(int n) {
        int result = 0;
        for (int i = 0; i < 32; i++)        // all 32 bits, including leading zeros
        {
            result <<= 1;                   // make room at the end of result
            result |= n & 1;                // copy n's last switch into that spot
            n >>= 1;                        // move n's next switch to the end
        }
        return result;
    }
}
//Time is O(32) = O(1): always 32 steps, no matter the input. Space is O(1)

//Why all 32 steps, even when n becomes 0 early? For n = 2 (000…0010), the reversed result is 0100…000: a 1 near the far left. If you stopped when n hit 0, that 1 would never be shifted far enough left.