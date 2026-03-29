public class Solution {
    public int FirstUniqChar(string s) {
        int uniq=-1;
        int count=0;
        for(int i=0;i<s.Length;i++)
        {
            for(int j=0;j<s.Length;j++)
            {
                if(i!=j&&s[i]==s[j])
                {
                    count++;
                }
                
            }   
            if(count==0){
               uniq=i;
                return uniq;
            }
            count=0;
        }
        return uniq;
    }
}