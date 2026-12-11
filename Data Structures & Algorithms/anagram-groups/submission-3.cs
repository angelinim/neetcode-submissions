public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var map = new Dictionary<string, List<string>>();

        foreach(string s in strs){
            var arr = new int[26];
            foreach(char c in s){
                arr[c-'a']++;
            }
            var compStr = string.Join(',', arr);
            if(map.TryGetValue(compStr, out var list)){
                list.Add(s);
            } else {
                var newList = new List<string>();
                newList.Add(s);
                map[compStr] = newList;
            }
        }

        return map.Values.ToList();
    }
}
