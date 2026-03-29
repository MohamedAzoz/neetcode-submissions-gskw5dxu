public class Solution {
    public int ScoreOfString(string s) {
        int scor=0;

       for(int i=0; i<(s.Length-1);i++)
       {
            scor+=(Math.Abs(s[i+1]-s[i])); 
       }
       return scor;
    }
}