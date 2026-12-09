public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        // use an int arr to track char counts
        // then use the int arr as the key
        var dict = new Dictionary<string, List<string>>(); 

        foreach(string s in strs){
            var charArr = new int[26];
            foreach(char c in s){
                charArr[c - 'a']++;
            }
            var key = string.Join(',', charArr);
            if(dict.TryGetValue(key, out var list)){
                list.Add(s);
            } else {
                var newList = new List<string>();
                newList.Add(s);
                dict[key] = newList;
            }
        }

        return dict.Values.ToList();
    }
}
