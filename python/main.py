class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def max_depth_rec(node: TreeNode | None, current: int) -> int:
    if node is None:
        return current

    max_left = max_depth_rec(node.left, current + 1)
    max_right = max_depth_rec(node.right, current + 1)

    return max(max_left, max_right)


def max_depth(root: TreeNode | None) -> int:
    if root is None:
        return 0

    return max_depth_rec(root, 0)


def run():
    root = TreeNode(3)
    root.left = TreeNode(9)
    root.right = TreeNode(20,
                          TreeNode(15),
                          TreeNode(7))

    print(max_depth(root))


if __name__ == '__main__':
    run()
