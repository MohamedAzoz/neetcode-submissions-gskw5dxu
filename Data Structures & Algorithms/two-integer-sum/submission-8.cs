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
        // var l=0;
        // var r=nums.Length-1;
        // while(l<r){
        //     var sum=nums[l]+nums[r];
        //     if(Math.Abs(sum)==Math.Abs(target)) 
        //       {return [l,r];}
        //     else if(Math.Abs(sum)<Math.Abs(target))
        //       {l++;}
        //     else
        //       { r--;}
        // }
         return [0,0];
    }
}
