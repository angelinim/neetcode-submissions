public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        var prefix = "";
        var pos = 0;

        while(true){
            char c;
            if(pos < strs[0].Length){
                c = strs[0][pos];
            } else {
                return prefix;
            }
            foreach(var s in strs){
                if(pos >= s.Length || s[pos] != c){
                    return prefix;
                }
            }
            prefix = $"{prefix}{c}";
            pos++;
        }
        return prefix;
    }
}