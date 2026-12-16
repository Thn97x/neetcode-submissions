public class Solution {
    public uint ReverseBits(uint n) {

        var bits = new List<int>();

        for(int i = 0; i<32; i++){
            if((n & (1<<i)) != 0){
                bits.Add(i);
            }
        }

        var bitReversed = new int[32];
        foreach(int bit in bits){
            bitReversed[bit] = 1;
        }

        uint output = Convert.ToUInt32(string.Join("", bitReversed), 2);
        return output;
        
    }
}
