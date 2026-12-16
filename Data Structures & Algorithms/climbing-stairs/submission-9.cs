public class Solution {
    public int ClimbStairs(int n) {     
        if(n==1){
            return 1;
        }
        int one = 1;
        int two = 2;

        for(int i = 0; i<n-2;i++){
            int tmp = two;
            two += one;
            one = tmp;
        }
        return two;
    }
}
