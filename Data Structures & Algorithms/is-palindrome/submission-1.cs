public class Solution {
    public bool IsPalindrome(string s) {
        string copie = "";

        foreach(var c in s){
            if(char.IsLetterOrDigit(c)){
                copie += char.ToLower(c);
            }
        }
        string copieReversed = new string(copie.Reverse().ToArray());
        
        return (copieReversed == copie);
    }
}
