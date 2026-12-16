public class Solution {
    public int[] CountBits(int n) {
        int[] tab = new int[n+1];

        for(int i = 0; i<n+1; i++){
            string bits = Convert.ToString(i, 2);
            foreach(char bit in bits){
                if(bit=='1'){
                    tab[i]++;
                }
            }
        }
        return tab;


    }
}
