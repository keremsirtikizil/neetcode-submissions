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
    
        int current_max = 0;
        max_depth(root, 0, ref current_max);

        return current_max;
    }

    private void max_depth(TreeNode root, int depth, ref int current_max){
        if(root == null) return;

        depth++;
        if(depth > current_max) current_max = depth;

        max_depth(root.left, depth, ref current_max);
        max_depth(root.right, depth, ref current_max);
    }
}
