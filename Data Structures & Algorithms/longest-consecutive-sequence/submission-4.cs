public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> storage = new HashSet<int>(nums);
        int max = 0;

        foreach(int num in nums){
            if(!storage.Contains(num-1)){
                int lenght = 1;
                while(storage.Contains(num + lenght)){
                    lenght++;
                }
                max = Math.Max(max, lenght);
            }
        }
        return max;
    }
}
