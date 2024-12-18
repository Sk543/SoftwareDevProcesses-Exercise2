using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx2
{
    //AVL Tree implementation for Assessed Exercise 2

    //Hints : 
    //Use lecture materials from Week 6A
    // and lab sheet 'Lab 6: AVL Trees' to aid with implementation...

    //You may need to adjust your other tree classes to allow your AVL tree
    // access to certain attributes and functions

    //See Lecture 5B for pointers for how to implement node removal within your tree

    //And don't forget to properly check and test your rotations, it's the whole point
    // of AVL Trees!

    // - Adam.M 

    class AVLTree<T> : BSTree<T> where T : IComparable
    {
        // Inserts an item into the AVL tree, ensuring the tree remains balanced.
        public new void InsertItem(T item)
        {
            root = InsertItem(item, root);
        }

        // Helper method for InsertItem. Recursively inserts a node and balances the tree.
        private Node<T> InsertItem(T item, Node<T> node)
        {
            if (node == null)
                return new Node<T>(item);

            if (item.CompareTo(node.Data) < 0)
                node.Left = InsertItem(item, node.Left); // Insert into left subtree
            else if (item.CompareTo(node.Data) > 0)
                node.Right = InsertItem(item, node.Right); // Insert into right subtree

            node = Balance(node); // Ensure the tree remains balanced
            return node;
        }

        // Removes an item from the AVL tree
        public new void RemoveItem(T item)
        {
            root = RemoveItem(item, root);
        }

        // Helper method for RemoveItem, Recursively removes a node
        private Node<T> RemoveItem(T item, Node<T> node)
        {
            if (node == null) return null; // Item not found

            if (item.CompareTo(node.Data) < 0)
                node.Left = RemoveItem(item, node.Left); // Remove from left subtree
            else if (item.CompareTo(node.Data) > 0)
                node.Right = RemoveItem(item, node.Right); // Remove from right subtree
            else
            {
                // Node with only one child or no child
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;

                // Node with two children: Get the inorder successor (smallest in the right subtree)
                Node<T> temp = FindMin(node.Right);
                node.Data = temp.Data;
                node.Right = RemoveItem(temp.Data, node.Right); // Remove the inorder successor
            }

            return Balance(node); // Ensure the tree remains balanced
        }

        // Finds the node with the smallest value
        private Node<T> FindMin(Node<T> node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        // Calculates the height of the subtree rooted at the given node
        private int Height(Node<T> node)
        {
            if (node == null)
                return -1; // Base case: height of an empty tree is -1

            return 1 + Math.Max(Height(node.Left), Height(node.Right)); // Recursive height calculation
        }

        // Balances the subtree
        private Node<T> Balance(Node<T> node)
        {
            int balanceFactor = Height(node.Left) - Height(node.Right);

            if (balanceFactor > 1) // Left heavy
            {
                if (Height(node.Left.Left) >= Height(node.Left.Right))
                {
                    node = RotateRight(node); // Right rotation
                }
                else
                {
                    node.Left = RotateLeft(node.Left); // Left-Right rotation
                    node = RotateRight(node);
                }
            }
            else if (balanceFactor < -1) // Right heavy
            {
                if (Height(node.Right.Right) >= Height(node.Right.Left))
                {
                    node = RotateLeft(node); // Left rotation
                }
                else
                {
                    node.Right = RotateRight(node.Right); // Right-Left rotation
                    node = RotateLeft(node);
                }
            }

            return node; // Return the balanced node
        }

        // Performs a right rotation on the subtree
        private Node<T> RotateRight(Node<T> node)
        {
            Node<T> temp = node.Left;
            node.Left = temp.Right;
            temp.Right = node;
            return temp;
        }
     
        // Performs a left rotation on the subtree
        private Node<T> RotateLeft(Node<T> node)
        {
            Node<T> temp = node.Right;
            node.Right = temp.Left;
            temp.Left = node;
            return temp;
        }
    } // End of class
}

