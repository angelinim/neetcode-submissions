public class Solution {
    public int LongestConsecutive(int[] nums) {
        var numset = new HashSet<int>(nums);
        var maxSeq = 0;

        foreach(var val in numset){
            if(!numset.Contains(val-1)){
                var v = val;
                var count = 0;
                while(numset.Contains(v++)){
                    count++;
                }
                maxSeq = Math.Max(count,maxSeq);
            }
        }

        return maxSeq;
    }
}
