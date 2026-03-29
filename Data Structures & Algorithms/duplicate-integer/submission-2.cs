public class Solution {
    public bool hasDuplicate(int[] nums) {
        var hash = new HashSet<int>();
        foreach(var item in nums)
        {
          if(hash.Contains(item)){
            return true;
          }
           hash.Add(item);
        }
        return false;
    }
}