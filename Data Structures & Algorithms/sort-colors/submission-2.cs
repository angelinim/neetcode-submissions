public class Solution {
    public void SortColors(int[] nums) {
        var buckets = new int[3];

        foreach(var n in nums){
            buckets[n]++;
        }
        var count = 0;
        for(var i = 0; i < buckets.Length; i++){
            while(buckets[i]>0){
                nums[count++] = i;
                buckets[i]--;
            }
        }
    }
}