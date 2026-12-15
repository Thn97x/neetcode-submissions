public class KthLargest {
    
    public List<int> elements;
    public int K;

    public KthLargest(int k, int[] nums) {
        elements = new List<int>(nums);
        K = k;
    }
    
    public int Add(int val) {
        this.elements.Add(val);
        elements.Sort();
        return elements[elements.Count - K];
    }
}
