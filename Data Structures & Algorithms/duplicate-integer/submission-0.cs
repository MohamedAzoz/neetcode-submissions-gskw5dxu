public class Solution {
    public bool hasDuplicate(int[] nums) {
        var hash = new Dictionary<string,int>();
        foreach(var item in nums)
        {
          if(hash.ContainsKey($"{item}")){
            return true;
          }
           hash.Add($"{item}",item);
        }
        return false;
    }
}