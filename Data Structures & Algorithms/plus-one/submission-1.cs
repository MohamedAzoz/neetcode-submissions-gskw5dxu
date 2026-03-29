public class Solution {
    public int[] PlusOne(int[] digits) {
        int ln=digits.Length;
        if(digits[ln-1]<9)
        {
            digits[ln-1]=digits[ln-1]+1;
            return digits;
        }
        digits[ln-1]=0;
        for(int i=ln-2;i>=0;i--)
        {
            var num=digits[i];
            if(num<9)
            {
                digits[i]=digits[i]+1;
                return digits;
            }
            digits[i]=0;
        }
        // if(digits[0]==0)
            return [1,..digits];
        // return digits; 
    }
}
