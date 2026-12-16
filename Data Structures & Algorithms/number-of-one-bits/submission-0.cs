public class Solution {
    public int HammingWeight(uint n) {
        if(n<0){
            return -1;
        }
        string bit = Convert.ToString(n, 2);
        int cpt = 0;
        foreach( char c in bit){
            if(c=='1'){
                cpt++;
            }
        }
        return cpt;
    }
}
