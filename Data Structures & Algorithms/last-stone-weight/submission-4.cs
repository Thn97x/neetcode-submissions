public class Solution {
    public int LastStoneWeight(int[] stones) {
        List<int> liste = new List<int>(stones);

        while (liste.Count > 1) {
            liste.Sort();

            int pMax = liste[liste.Count - 1];
            liste.RemoveAt(liste.Count - 1);

            int dMax = liste[liste.Count - 1];
            liste.RemoveAt(liste.Count - 1);

            if (pMax != dMax) {
                liste.Add(pMax - dMax);
            } 
        }
        if (liste.Count == 1) {
            return liste[0];
        }
        return 0;
    }
}
