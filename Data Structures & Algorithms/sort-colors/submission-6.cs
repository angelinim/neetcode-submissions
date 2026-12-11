public class Solution {
    public void SortColors(int[] nums) {
        // dutch national flag algorithm
        var l = 0;
        var r = nums.Length - 1;
        
        for(var i = 0; i <= r;){
            if(nums[i] == 0){
                (nums[l], nums[i]) = (nums[i], nums[l]);
                l++;
                i++;
            } else if(nums[i] == 2){
                (nums[r], nums[i]) = (nums[i], nums[r]);
                r--;
            } else if(nums[i] == 1){
                i++;
            }
        }
    }
}