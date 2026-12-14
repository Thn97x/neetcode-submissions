public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length){
            return false;
        }
        Dictionary<char, int> dicoS = new Dictionary<char, int>();
        Dictionary<char, int> dicoT = new Dictionary<char, int>();
        
        for(int i = 0;i<s.Length;i++){
            dicoS[s[i]] = dicoS.GetValueOrDefault(s[i]) + 1;
            dicoT[t[i]] = dicoT.GetValueOrDefault(t[i]) + 1;
        }

        foreach(char x in dicoS.Keys){
            if(dicoS.GetValueOrDefault(x) != dicoT.GetValueOrDefault(x)){
                return false;
            }
        }

        return true;
    }
}
