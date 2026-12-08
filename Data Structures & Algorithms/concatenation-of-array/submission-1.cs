public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var list = new List<int>(nums);

        foreach (var n in nums){
            list.Add(n);
        }
        return list.ToArray();
    }
}