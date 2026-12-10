public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // dict to store numbers and their frequency
        // sort the key, value pairs by freq
        // create an arr with k values and input the 
        // k most freq values

        var dict = new Dictionary<int,int>();
        var ans = new int[k];

        foreach(var n in nums){
            if(dict.TryGetValue(n, out var count)){
                dict[n] = count + 1;
            } else {
                dict[n] = 1;
            }
        }

        List<KeyValuePair<int,int>> pairList = [.. dict];
        pairList.Sort((a,b) => b.Value.CompareTo(a.Value));

        var i = 0;
        foreach(var kv in pairList){
            ans[i++] = kv.Key;
            if(i >= ans.Length){
                break;
            }
        }

        return ans;
    }
}
















