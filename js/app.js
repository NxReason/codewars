function TreeNode(val, left, right) {
  this.val = val === undefined ? 0 : val;
  this.left = left === undefined ? null : left;
  this.right = right === undefined ? null : right;
}

function sortedArrayToBST(nums) {
  if (nums.length === 0) return null;

  const center = Math.floor(nums.length / 2);
  const root = new TreeNode(nums[center]);

  root.left = sortedArrayToBST(nums.slice(0, center), root);
  root.right = sortedArrayToBST(nums.slice(center + 1), root);

  return root;
}

console.log(sortedArrayToBST([-10, -3, 0, 5, 9]));

// const values = [4];
// const center = Math.floor(values.length / 2);
// console.log(values[center]);

// console.log(values.slice(0, center));
// console.log(values.slice(center));
