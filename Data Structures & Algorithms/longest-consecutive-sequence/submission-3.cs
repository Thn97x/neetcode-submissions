public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length <= 1){
            return nums.Length;
        }
        Array.Sort(nums);
        
        int i = 0;
        List<int> storage = new List<int>();
        while(i<nums.Length-1){
            int cpt = 1;
            while(i < nums.Length - 1 && (nums[i] == nums[i+1] || nums[i]+1 == nums[i+1])){
                if(nums[i]+1 == nums[i+1]){
                    cpt++;
                }
                i++;                
            }
            i++;
            storage.Add(cpt);
        }
        
        storage.Sort();
        return storage[storage.Count-1];
    }
}
