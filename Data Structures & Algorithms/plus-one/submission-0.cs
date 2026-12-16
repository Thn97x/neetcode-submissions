public class Solution {
    public int[] PlusOne(int[] digits) {
        bool carry = true;

        for(int j = digits.Length-1; j>=0; j--){
            if(carry){
                if(digits[j] == 9){
                    digits[j] = 0;
                }
                else{
                    digits[j]++;
                    carry = false;
                }
            }
        }
        if(carry){
            int[] result = new int[digits.Length+1];
            result[0]=1;
            for(int i = 0; i<digits.Length; i++){
                result[i+1] = digits[i];
            }
            return result;
        }
        return digits;
    }
}
