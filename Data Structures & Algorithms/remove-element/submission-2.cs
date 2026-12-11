public class Solution {
    public int RemoveElement(int[] nums, int val) {
        // do the actual 2 pointer soln
        // with a for loop and count
        var writer = 0;
        for(var reader = 0; reader < nums.Length; reader++){
            if(nums[reader] != val){
                nums[writer++] = nums[reader];
            }
        }
        return writer;
    }
}