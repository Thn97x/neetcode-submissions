public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        var cpt = new Dictionary<char, int>();
        for(int i = 0; i<s.Length; i++){
            cpt[s[i]] = cpt.GetValueOrDefault(s[i]) + 1;
            cpt[t[i]] = cpt.GetValueOrDefault(t[i]) - 1;
        }

        foreach(int val in cpt.Values){
            if(val!=0){
                return false;
            }
        }
        return true;
    }
}
