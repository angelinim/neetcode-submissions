public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        var dics = new Dictionary<char,int>();
        var dict = new Dictionary<char,int>();

        for(var i = 0; i < s.Length; i++){
            if(dics.TryGetValue(s[i], out int count)){
                dics[s[i]] = count+1;
            } else {
                dics[s[i]] = 1;
            }
            if(dict.TryGetValue(t[i], out int countt)){
                dict[t[i]] = countt+1;
            } else {
                dict[t[i]] = 1;
            }
        }

        foreach(var (key,val) in dics){
            if(!dict.TryGetValue(key, out int count) || count != val){
                return false;
            }
        }

        return true;
    }
}
