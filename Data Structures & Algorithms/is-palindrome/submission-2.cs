public class Solution {
    public bool IsPalindrome(string s) {
        var st = 0;
        var en = s.Length-1;
        while(st < en){
            while(en >= st && !char.IsLetterOrDigit(s[en])){
                en--;
            }
            while(st <= en && !char.IsLetterOrDigit(s[st])){
                st++;
            }
            if(st < en &&char.ToLower(s[st]) != char.ToLower(s[en])){
                return false;
            }
            st++;
            en--;
        }
        return true;
    }
}
