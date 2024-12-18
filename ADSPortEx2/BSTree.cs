using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx2
{
    //Binary Search Tree implementation for Assessed Exercise 2

    //Hints : 
    //Use lecture materials from Week 5
    // and lab sheet 'Lab 5: BinTree and BSTree' to aid with implementation...

    //For the Update function for 2B, consider the different cases that could occur
    // during your insert recursion and consider how you could navigate your tree to find
    // the correct entry to change...

    // - Adam.M 

    class BSTree<T> : BinTree<T> where T : IComparable
    {
        // Inserts an item into the binary search tree.
        public void InsertItem(T item)
        {
            root = InsertItem(item, root);
        }

        // Helper method for InsertItem. Recursively finds the correct position for the new item.
        private Node<T> InsertItem(T item, Node<T> node)
        {
            if (node == null)
                return new Node<T>(item);

            if (item.CompareTo(node.Data) < 0)
                node.Left = InsertItem(item, node.Left); // Insert into left subtree
            else if (item.CompareTo(node.Data) > 0)
                node.Right = InsertItem(item, node.Right); // Insert into right subtree

            return node;
        }

        // Calculates the height of the binary search tree.
        public int Height()
        {
            return Height(root);
        }

        // Helper method for Height.
        private int Height(Node<T> node)
        {
            if (node == null)
                return -1; // Base case: height of an empty tree is -1

            return 1 + Math.Max(Height(node.Left), Height(node.Right)); // Recursive height calculation
        }

        // Counts the total number of nodes in the binary search tree.
        public int Count()
        {
            return Count(root);
        }

        // Helper method for Count.
        private int Count(Node<T> node)
        {
            if (node == null)
                return 0; // Base case: no nodes in an empty tree

            return 1 + Count(node.Left) + Count(node.Right); // Sum nodes in left and right subtrees
        }

        // Updates the data of an existing node in the binary search tree.
        public void Update(T item)
        {
            Node<T> node = FindNode(item, root);
            if (node != null)
            {
                node.Data = item; // Update the node's data
            }
        }

        // Finds a node with the specified data in the binary search tree.
        private Node<T> FindNode(T item, Node<T> node)
        {
            if (node == null || item.CompareTo(node.Data) == 0)
                return node; // base case: node is null or data matches

            if (item.CompareTo(node.Data) < 0)
                return FindNode(item, node.Left); // Search in left subtree

            return FindNode(item, node.Right); // Search in right subtree
        }
    } //End of class

}
