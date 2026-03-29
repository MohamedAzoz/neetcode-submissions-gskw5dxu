public class Solution {
    public bool IsPalindrome(string s) {
        var l=0;
        var r=s.Length-1;
        while(l<r)
        {
             
             while (l < r && !(char.IsLetterOrDigit(s[l])) ) {
                l++;
            }
            while (r > l && !(char.IsLetterOrDigit(s[r]))) {
                r--;
            }
            if(char.ToLower(s[l]) != char.ToLower(s[r])) 
                  return false;
            else{
                l++;
                r--;
            }
        }
        return true;
    }
       public bool AlphaNum(char c) {
        return (c >= 'A' && c <= 'Z' ||
                c >= 'a' && c <= 'z' ||
                c >= '0' && c <= '9');
    }
}
