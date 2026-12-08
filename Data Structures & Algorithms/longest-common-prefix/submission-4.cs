public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        var prefix = "";

        for(var i = 0; i < strs[0].Length; i++){
            var cur = strs[0][i];
            foreach(var s in strs){
                if(i >= s.Length || s[i] != cur){
                    return prefix;
                }
            }
            prefix = $"{prefix}{cur}";
        }
        return prefix;
    }
}