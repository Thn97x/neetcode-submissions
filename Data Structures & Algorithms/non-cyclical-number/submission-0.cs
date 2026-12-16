public class Solution {
    public bool IsHappy(int n) {

        var cpt = new Dictionary<int,int>();

        if(Compteur(n)){
            return true;
        }
        return false;

        bool Compteur(int n){
            var l = n.ToString();
            int sum = 0;

            foreach(char c in l){
                int m = c - '0';
                sum += m*m;
            }

            if(sum == 1){
                return true;
            }

            if(cpt.GetValueOrDefault(sum) == 1){
                return false;
            }
            cpt[sum] = 1;
            return Compteur(sum);
        }
    }
}
