public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, int> count = new Dictionary<int,int>();

        foreach(int num in nums){

            count[num] = count.GetValueOrDefault(num) + 1;
            if(count[num] > 1){
                return true;
            }
            
        }
        return false;
    }
}