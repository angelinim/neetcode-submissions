public class Solution {
    public int MajorityElement(int[] nums) {
        var map = new Dictionary<int,int>();
        var maj = (int)Math.Ceiling((double)nums.Length/2);

        foreach(var n in nums){
            if(map.TryGetValue(n, out var count)){
                map[n] = ++count;
            } else {
                map.Add(n,1);
                count = 1;
            }
            
            if(count >= maj){
                return n;
            }
        }

        return 0;
    }
}