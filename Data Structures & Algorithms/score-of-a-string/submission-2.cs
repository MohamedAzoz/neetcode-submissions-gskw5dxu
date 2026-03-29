public class Solution {
    public int ScoreOfString(string s) {
        int scor=0;

       for(int i=0; i<(s.Length-1);i++)
       {
            scor+=((s[i+1]-s[i])<0)?(s[i+1]-s[i])*-1:(s[i+1]-s[i]); 
       }
       return scor;
    }
}