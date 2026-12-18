public class Solution {
    public int Reverse(int x)
    {
        int result = 0;
        while (x != 0)
        {
            int digit = x % 10;                       // pop the last digit (negative if x is negative)
            x /= 10;

            if (result > int.MaxValue / 10 || result < int.MinValue / 10)
                return 0;                             // result × 10 would overflow

            result = result * 10 + digit;             // push the digit
        }
        return result;
    }
}
//"Time is O(number of digits), at most 10 for an int, so effectively O(1). Space is O(1)."



//Brute force
// "Convert to a string, reverse it, and parse it back, catching overflow. It works, but it uses strings, and a typical overflow