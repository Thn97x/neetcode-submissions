public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var cpt = new Dictionary<int, int>();

        foreach(var num in nums){
            cpt[num] = cpt.GetValueOrDefault(num) + 1;
        }

        var res = cpt.Select(entry => new int[] {entry.Value, entry.Key}).ToList();
        res.Sort((a,b) => b[0].CompareTo(a[0]));

        var output = new int[k];
        for(int i = 0; i<k; i++){
            output[i] = res[i][1];
        }

        return output;
    }
}
