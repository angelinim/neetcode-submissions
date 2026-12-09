public class Solution {
    public int MajorityElement(int[] nums) {
        int majority = (int)Math.Ceiling((double)nums.Length/2);
        var count = 0;
        Array.Sort(nums);
        var cur = nums[0];

        foreach(int n in nums){
            if(n == cur){
                count++;
            } else {
                count = 1;
                cur = n;
            }
            if(count >= majority){
                break;
            }
        }

        Console.WriteLine(count);
        return cur;
    }
}