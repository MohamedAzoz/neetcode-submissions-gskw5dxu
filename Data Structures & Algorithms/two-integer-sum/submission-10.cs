public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        for(int i=0;i<nums.Length;i++)
        {
            for(int j=i+1;j<nums.Length;j++)
            {
              var sum=nums[i]+nums[j];
              if(sum==target) return [i,j];
            }
        }
        
        return [0,0];
    }
}
