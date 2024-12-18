using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx2
{
    //Binary Tree implementation for Assessed Exercise 2

    //Hints : 
    //Use lecture materials from Week 4B
    // and lab sheet 'Lab 5: BinTree and BSTree' to aid with implementation...

    // - Adam.M 
    class BinTree<T> where T : IComparable
    {
        protected Node<T> root;

        // constructor to intialise the root node as null
        public BinTree()
        {
            root = null;
        }

        // Wrapper for InOrder traversal
        public string GetInOrder()
        {
            string buffer = "";
            InOrder(ref buffer, root);
            return buffer;
        }

        // Wrapper for PreOrder traversal
        public string GetPreOrder()
        {
            string buffer = "";
            PreOrder(ref buffer, root);
            return buffer;
        }

        // Wrapper for PostOrder traversal
        public string GetPostOrder()
        {
            string buffer = "";
            PostOrder(ref buffer, root);
            return buffer;
        }


        //Functions for EX.2A
        // InOrder traversal - visits nodes in LEFT, ROOT, RIGHT ORDER
        // Adds node data to the buffer in sorted order for a binary search tree.
        public void InOrder(ref string buffer, Node<T> node)
        {
            if (node != null)
            {
                InOrder(ref buffer, node.Left); // visits left subtree
                buffer += node.Data.ToString() + "\n"; // visits root
                InOrder(ref buffer, node.Right); // visits right subtree
            }
        }

        // Preorder traversal - visits nodes is root,left,right order
        public void PreOrder(ref string buffer, Node<T> node)
        {
            if (node != null)
            {
                buffer += node.Data.ToString() + "\n"; // visits root
                PreOrder(ref buffer, node.Left); // visits left subtree
                PreOrder(ref buffer, node.Right); // visits right subtree
            }
        }

        // PostOrder traversal - visits nodes in left,right,root order
        public void PostOrder(ref string buffer, Node<T> node)
        {
            if (node != null)
            {
                PostOrder(ref buffer, node.Left);
                PostOrder(ref buffer, node.Right);
                buffer += node.Data.ToString() + "\n";
            }
        }

        //Free space, use as necessary to address task requirements... 





    } // End of class
}
