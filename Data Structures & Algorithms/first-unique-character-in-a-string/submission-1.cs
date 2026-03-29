public class Solution {
    public int FirstUniqChar(string s) {
        for(int i=0;i<s.Length;i++)
        {
            bool flag=false;
            for(int j=0;j<s.Length;j++)
            {
                if(i==j) continue;
                if(s[i]==s[j])
                    flag=true;
            }   
            if(!flag)
                return i;
        }
        return -1;
    }
}