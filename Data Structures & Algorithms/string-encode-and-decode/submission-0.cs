public class Solution {

    public string Encode(IList<string> strs) {
        if (strs.Count == 0) return "";
        var size = new List<int>();
        StringBuilder encode = new StringBuilder();

        foreach(string str in strs){
            size.Add(str.Length);
        }

        foreach(int s in size){
            encode.Append(s).Append(',');
        }
        encode.Append('#');

        foreach(string str in strs){
            encode.Append(str);
        }

        return encode.ToString();
    }

    public List<string> Decode(string s) {
        if(s.Length == 0) return new List<string>();

        var sizes = new List<int>();
        var res = new List<string>();

        int i = 0;
        while(s[i] != '#'){
            int j = i;
            while(s[j] != ','){
                j++;
            }
            sizes.Add(int.Parse(s.Substring(i, j-i)));
            i = j+1;
        }
        i++;
        foreach(int size in sizes){
            res.Add(s.Substring(i, size));
            i += size;
        }

        return res;

   }
}
