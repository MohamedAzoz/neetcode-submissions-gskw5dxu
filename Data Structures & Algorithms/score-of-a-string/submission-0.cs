public class Solution {
    public int ScoreOfString(string s) {
        int scor=0;

       for(int i=0; i<(s.Length-1);i++)
       {
            int j=i+1;
            int f=((int)s[i]);
           int l=((int)s[j]);
                var sc=Math.Abs(l-f);
                scor+=(sc); 
       }
       return scor;
    }
}