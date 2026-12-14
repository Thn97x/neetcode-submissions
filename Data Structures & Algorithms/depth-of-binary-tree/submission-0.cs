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
    public int MaxDepth(TreeNode root) {
        if(root == null){
            return 0;
        }

        int maxLeft = 1;
        int maxRight = 1;

        if(root.left != null){
            maxLeft = MaxDepth(root.left)+1;
        }
        if(root.right != null){
            maxRight = MaxDepth(root.right)+1;
        }


        return Math.Max(maxRight, maxLeft);
    }
}
