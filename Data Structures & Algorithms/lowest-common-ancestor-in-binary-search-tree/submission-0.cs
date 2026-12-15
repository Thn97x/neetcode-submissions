/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        
        if(root == null || p == null || q == null){
            return null;
        }
        var curr = root;
        if(Math.Max(q.val,p.val) < curr.val){
            curr = curr.left;
            return LowestCommonAncestor(curr, p, q);
        }
        else if(Math.Min(q.val, p.val) > curr.val){
            curr = curr.right;
            return LowestCommonAncestor(curr, p, q);
        }
        return curr;
    }
}
