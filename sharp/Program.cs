TreeNode tn = new(
  1,
  new TreeNode(2),
  new TreeNode(2, new TreeNode(3), new TreeNode(3, new TreeNode(4), new TreeNode(4)))
);

Console.WriteLine(Solution.IsBalanced(tn));

Console.WriteLine(Solution.Depth(tn, 0));

public class Solution
{
  public static bool IsBalanced(TreeNode? root)
  {
    if (root == null) return true;

    if (Math.Abs(Depth(root.left, 1) - Depth(root.right, 1)) > 1) return false;

    return IsBalanced(root.left) && IsBalanced(root.right);
  }

  public static int Depth(TreeNode? node, int current)
  {
    if (node == null) return current;

    int depthLeft = Depth(node.left, current + 1);
    int depthRight = Depth(node.right, current + 1);
    int maxBranch = Math.Max(depthLeft, depthRight);

    return maxBranch;
  }
}

public class TreeNode
{
  public int val;
  public TreeNode? left;
  public TreeNode? right;
  public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
  {
    this.val = val;
    this.left = left;
    this.right = right;
  }
}

