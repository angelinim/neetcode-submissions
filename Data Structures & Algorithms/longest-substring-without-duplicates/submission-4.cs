public class Solution {
    public int LengthOfLongestSubstring(string s) {
        // sliding window that extends when no new char was found
        // hashset to track 
        // if the character is unique, extend the window
        // what happens if we encounter a duplicate char? 
            // shrink window and remove char I think would work
        var set = new HashSet<char>();
        var maxWindowLen = 0;
        var curWindowLen = 0;
        // start and end of window
        var st = 0;
        var en = 0;

        while(st < s.Length && en < s.Length){
            // tryadd returns false if item already
            // exists in set
            if(!set.Add(s[en])){
                set.Remove(s[st++]);
                curWindowLen--;
            } else {
                // item was added and is unique
                maxWindowLen = Math.Max(++curWindowLen, maxWindowLen);
                en++;
            }
        }


        return maxWindowLen;
    }
}












