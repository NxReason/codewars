#include <iostream>

struct TreeNode {
  int val;
  TreeNode *left;
  TreeNode *right;

  TreeNode() : val(0), left(nullptr), right(nullptr) {}
  TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
  TreeNode(int x, TreeNode *left, TreeNode *right) : val(x), left(left), right(right) {}
};

bool isSymRec(TreeNode* left, TreeNode* right) {
  if (left == nullptr && right == nullptr) return true;
  if (left == nullptr || right == nullptr) return false;

  bool sameValue = left->val == right->val;

  return sameValue && isSymRec(left->left, right->right) && isSymRec(left->right, right->left);
}

bool isSymmetric(TreeNode *root) {
  if (root == nullptr) return false;

  return isSymRec(root->left, root->right);
}

int main() {
  std::cout << "hello" << '\n'; 

  return 0;
}