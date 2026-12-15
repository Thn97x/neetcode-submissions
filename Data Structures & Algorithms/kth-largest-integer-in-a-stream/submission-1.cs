public class KthLargest {

    public int K;
    public List<int> elements;

    public KthLargest(int k, int[] nums) {
        K = k;
        elements = new List<int>(nums);
    }
    
    public int Add(int val) {
        elements.Add(val);
        elements.Sort();
        return elements[elements.Count - K];
    }
}
