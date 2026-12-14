public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> couple = new Dictionary<int, int>();

        for(int i =0; i<nums.Length; i++){
            var partner = target - nums[i];

            if(couple.TryGetValue(partner, out int j)){
                return new int[] {j,i};
            }
            couple[nums[i]] = i;
        }
        return new int[0];
    }
}
