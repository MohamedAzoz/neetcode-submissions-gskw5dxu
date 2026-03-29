public class Solution {
    public int LengthOfLastWord(string s) {
        var str=s.Split(' ',StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (string fruit in str)
{
    Console.WriteLine(fruit);
}
        return str[str.Length-1].Length;
    }
}