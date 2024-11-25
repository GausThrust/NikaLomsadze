using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_14
{
    //Bonus Task

    public class BinarySearchTree<T> where T : IComparable<T>
    {
        private class Node
        {
            public T Value;
            public Node Left;
            public Node Right;

            public Node(T value)
            {
                Value = value;
                Left = null;
                Right = null;
            }
        }

        private Node root;

        public BinarySearchTree()
        {
            root = null;
        }

        
        public void Add(T value)
        {
            root = AddRecursive(root, value);
        }

        private Node AddRecursive(Node node, T value)
        {
            if (node == null)
            {
                return new Node(value);
            }

            int compare = value.CompareTo(node.Value);
            if (compare < 0)
            {
                node.Left = AddRecursive(node.Left, value);
            }
            else if (compare > 0)
            {
                node.Right = AddRecursive(node.Right, value);
            }

            return node;
        }

        
        public bool Search(T value)
        {
            return SearchRecursive(root, value);
        }

        private bool SearchRecursive(Node node, T value)
        {
            if (node == null)
            {
                return false;
            }

            int compare = value.CompareTo(node.Value);
            if (compare == 0)
            {
                return true;
            }
            else if (compare < 0)
            {
                return SearchRecursive(node.Left, value);
            }
            else
            {
                return SearchRecursive(node.Right, value);
            }
        }

        
        public void InOrderTraversal()
        {
            InOrderTraversalRecursive(root);
        }

        private void InOrderTraversalRecursive(Node node)
        {
            if (node == null) return;

            InOrderTraversalRecursive(node.Left);
            Console.WriteLine(node.Value);
            InOrderTraversalRecursive(node.Right);
        }
    }
}
