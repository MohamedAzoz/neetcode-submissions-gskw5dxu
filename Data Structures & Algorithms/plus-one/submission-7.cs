public class Solution {
    public int[] PlusOne(int[] digits) {
        int ln=digits.Length;
        for(int i=ln-1;i>=0;i--)
        {
            var num=digits[i];
            if(num<9)
            {
                digits[i]=digits[i]+1;
                return digits;
            }
            digits[i]=0;
        }
        int[] result = new int[ln + 1];
        result[0] = 1;
        return result;
    }
}
