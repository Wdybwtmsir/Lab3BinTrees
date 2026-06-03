using System;
using System.Collections.Generic;

namespace Lab3BinTrees
{
    public class BinaryTree<T>
    {
        public BinaryTreeNode<T> Root { get; set; }

        public BinaryTree()
        {
            Root = null;
        }

        // обходы=ъ 
        private void TraversePreOrder(BinaryTreeNode<T> node, List<BinaryTreeNode<T>> result)
        {
            if (node != null)
            {
                result.Add(node);
                TraversePreOrder(node.Left, result);
                TraversePreOrder(node.Right, result);
            }
        }

        private void TraverseInOrder(BinaryTreeNode<T> node, List<BinaryTreeNode<T>> result)
        {
            if (node != null)
            {
                TraverseInOrder(node.Left, result);
                result.Add(node);
                TraverseInOrder(node.Right, result);
            }
        }

        private void TraversePostOrder(BinaryTreeNode<T> node, List<BinaryTreeNode<T>> result)
        {
            if (node != null)
            {
                TraversePostOrder(node.Left, result);
                TraversePostOrder(node.Right, result);
                result.Add(node);
            }
        }

        public List<BinaryTreeNode<T>> Traverse(TraversalEnum mode)
        {
            List<BinaryTreeNode<T>> nodes = new List<BinaryTreeNode<T>>();
            switch (mode)
            {
                case TraversalEnum.PREORDER:
                    TraversePreOrder(Root, nodes);
                    break;
                case TraversalEnum.INORDER:
                    TraverseInOrder(Root, nodes);
                    break;
                case TraversalEnum.POSTORDER:
                    TraversePostOrder(Root, nodes);
                    break;
            }
            return nodes;
        }

        // ыыаыы 5 дерево
       
        public int CountLeftChildren()
        {
            return CountLeftChildrenRecursive(Root, false);
        }

        private int CountLeftChildrenRecursive(BinaryTreeNode<T> node, bool isLeftChild)
        {
            if (node == null)
                return 0;

            int count = isLeftChild ? 1 : 0;
            count += CountLeftChildrenRecursive(node.Left, true);
            count += CountLeftChildrenRecursive(node.Right, false);
            return count;
        }

        // бябяябя 15 дерево
        public void PrintFirstN(int n)
        {
            int counter = 0;
            PrintFirstNRecursive(Root, n, ref counter);
            Console.WriteLine();
        }

        private void PrintFirstNRecursive(BinaryTreeNode<T> node, int n, ref int counter)
        {
            if (node == null || counter >= n)
                return;

            PrintFirstNRecursive(node.Left, n, ref counter);

            if (counter < n)
            {
                Console.Write(node.Data + " ");
                counter++;
            }

            PrintFirstNRecursive(node.Right, n, ref counter);
        }

        // 24 дерево йоу 
        public BinaryTreeNode<T> FindLastMaxOdd()
        {
            if (Root == null)
                return null;

            BinaryTreeNode<T> result = null;
            int maxOdd = int.MinValue;
            FindLastMaxOddRecursive(Root, ref result, ref maxOdd);
            return result;
        }

        private void FindLastMaxOddRecursive(BinaryTreeNode<T> node, ref BinaryTreeNode<T> result, ref int maxOdd)
        {
            if (node == null)
                return;

            FindLastMaxOddRecursive(node.Left, ref result, ref maxOdd);

            int value = Convert.ToInt32(node.Data);
            if (value % 2 != 0)
            {
                if (value >= maxOdd)
                {
                    maxOdd = value;
                    result = node;
                }
            }

            FindLastMaxOddRecursive(node.Right, ref result, ref maxOdd);
        }
    }
}