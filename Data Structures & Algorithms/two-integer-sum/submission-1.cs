public class Solution {
    public int[] TwoSum(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>();   // valeur -> indice
        for (int i = 0; i < nums.Length; i++)
        {
            int partner = target - nums[i];
            if (seen.TryGetValue(partner, out int j))
                return new int[] {j , i };   // le plus petit indice d'abord
            seen[nums[i]] = i;
        }
        return new int[0];   // n'arrive jamais : l'énoncé garantit une solution
    }
}
