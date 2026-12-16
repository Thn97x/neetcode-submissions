public class Solution {
    public int SingleNumber(int[] nums) {
        if(nums.Length == 1){
            return nums[0];
        }

        var unique = new Dictionary<int,int>();

        for(int i = 0; i<nums.Length;i++){
            if(unique.TryGetValue(nums[i], out int val)){
                unique[nums[i]] = val+1;
            }else{
                unique[nums[i]] = 1;
            }
            
        }

        foreach(int key in unique.Keys){
            if(unique[key] == 1){
                return key;
            }
        }
        return -1;

    }
}
