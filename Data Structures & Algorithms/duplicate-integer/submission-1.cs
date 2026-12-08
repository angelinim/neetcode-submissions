public class Solution {
    public bool hasDuplicate(int[] nums) {
        var map = new HashSet<int>();

        foreach(var n in nums){
            if(!map.Add(n)){
                return true;
            }
        }

        return false;
    }
}