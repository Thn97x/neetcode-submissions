public class Solution {
    public int[] CountBits(int n) {
        int[] tab = new int[n+1];

        for(int num = 0;num<n+1; num++){
            for(int i =0; i<32; i++){
                if((num & (1<<i)) != 0){
                    tab[num]++;
                }
            }
        }
        return tab;
    }
}
