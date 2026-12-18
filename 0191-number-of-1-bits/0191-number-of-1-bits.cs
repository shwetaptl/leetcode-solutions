public class Solution {
    public int HammingWeight(int n) {
        int count = 0;
        while (n != 0)
        {
            count += n & 1;      // is the last switch ON? (adds 1 or 0)
            n >>= 1;             // slide right: the next switch moves to the end
        }
        return count;
    }
}
//Time: O(number of bits) ≤ 32 steps. Space: O(1).



// public int HammingWeight(int n)
// {
//     int count = 0;
//     while (n != 0)
//     {
//         n &= n - 1;          // erase the lowest ON switch
//         count++;             // one more 1 counted
//     }
//     return count;
// }
//"Time is O(k), where k is the number of 1 bits, at most 32. Space is O(1)."