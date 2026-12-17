public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dico = new Dictionary<string, List<string>>();

        foreach(var mot in strs){
            var code = new int[26];
            foreach(char c in mot){
                code[c - 'a']++;
            }
            string key = string.Join(",", code);

            if(!dico.ContainsKey(key)){
                dico[key] = new List<string>();
            }
            dico[key].Add(mot);
        }

        return dico.Values.ToList();
    }
}
