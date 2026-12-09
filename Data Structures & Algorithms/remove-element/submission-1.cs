public class Solution {
    public int RemoveElement(int[] nums, int val) {
        if(nums.Length == 0){
            return 0;
        }
        var writer = nums.Length-1;
        var reader = 0;

        while(writer > reader){
            while(writer >= reader && nums[writer] == val){
                writer--;
            }
            while(reader < writer && nums[reader] != val){
                reader++;
            }
            if(nums[reader] == val && writer > reader){
                (nums[writer], nums[reader]) = (nums[reader], nums[writer]);
                writer--;
            }
        }

        if(reader == 0 && nums[reader] == val){
            return 0;
        }
        return reader+1;
    }
}