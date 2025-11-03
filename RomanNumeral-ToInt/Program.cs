public class Solution {

    private static readonly Dictionary<char, int> romanMap = new Dictionary<char, int>()
    {
        {'I', 1},
        {'V', 5},
        {'X', 10},
        {'L', 50},
        {'C', 100},
        {'D', 500},
        {'M', 1000}
    };

    public int RomanToInt(string s) {

        int total = 0;
        int maxFromRight = 0;

        for (int i = s.Length -1; i >= 0; i--) {
            char currentSymbol = s[i];
            int value = romanMap [currentSymbol];

            if (value >= maxFromRight) {
                total += value;
                maxFromRight = value;
            } else {
                total -= value;
            }
        }
        return total;
    }
}

