using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace CSCI312_FinalProject
{
    public class HuffmanNode : IComparable<HuffmanNode>
    {
        //Properties declared for node creation. Char node is nullable due to there not being an association between combined nodes
        //and a character value
        public char? Character { get; set; }
        public int Frequency { get; set; }
        public HuffmanNode Left { get; set; }
        public HuffmanNode Right { get; set; }

        //Returns as true if the node has no left or right child
        public bool IsLeaf
        {
            get { return Left == null && Right == null; }
        }

        //When sort is called on a collection of HuffManNode objects, this defines the relation between them based on their
        //frequency
        public int CompareTo(HuffmanNode node)
        {
            return Frequency.CompareTo(node.Frequency);
        }

        public static HuffmanNode BuildTree(List<CharacterFrequency> frequencies)
        {
            //Initialize queue using custom priority queue 
            var queue = new PriorityQueue<HuffmanNode>();

            //Create a node for each item in our frequencies list, then enqueue it, which reorders the list based on frequency
            //as sort is called after addition
            foreach (var item in frequencies)
            {
                var node = new HuffmanNode { Character = item.GetCharacter(), Frequency = item.GetFrequency() };

                queue.Enqueue(node);
            }

            //As long as our queue has more than one elements in it...
            while (queue.Count() > 1)
            {
                //Initialize variables as the result of dequeuing the next two objects with the lowest frequency
                var left = queue.Dequeue();
                var right = queue.Dequeue();

                //Create a parent node that's frequency is the total of the left and right nodes
                var parentNode = new HuffmanNode
                {
                    Frequency = left.Frequency + right.Frequency,
                    Left = left,
                    Right = right
                };

                //Queue the resulting node 
                queue.Enqueue(parentNode);
            }

            //Returning the root tree node
            return queue.Dequeue();
        }

        public static void GenerateHuffmanCode(Dictionary<char, string> codeDictionary, HuffmanNode node, string code)
        {
            //Return if we call GenerateHuffmanCode without a child
            if (node == null)
            {
                return;
            }

            //If we determine that the node is a leaf(no children) we assign the dictionary element with the key of the
            //nodes character value to the total huffman code string
            if (node.IsLeaf)
            {
                codeDictionary[node.Character.Value] = code;
            }

            //Recursive call to generate code for children, assigning the code to have an aditional 0 or 1 depending on left
            //or right traversal
            GenerateHuffmanCode( codeDictionary, node.Left, code + "0");
            GenerateHuffmanCode( codeDictionary, node.Right, code + "1");
        }

        public static string textEncoder(Dictionary<char, string> codeDictionary, string inputText)
        {
            var stringBuilder = new StringBuilder();

            //Based on the character in the inputText, we append the huffman code for that character to the string
            foreach (char c in inputText)
            {
                stringBuilder.Append(codeDictionary[c]);
            }

            return stringBuilder.ToString();
        }

        public static string textDecoder(HuffmanNode rootNode, string encodedText)
        {
            var decodedString = new StringBuilder();
            var currentNode = rootNode;

            foreach(char value in encodedText)
            {
                //Itterate through each value in the encoded text, using 0 and 1 to know which node to travel to
                if (value == '0')
                {
                    currentNode = currentNode.Left;
                } else
                {
                    currentNode = currentNode.Right;
                }

                //If currentNode has no children, we append the character value at that node to the string, then reset traversal
                if (currentNode.IsLeaf)
                {
                    decodedString.Append(currentNode.Character);
                    currentNode = rootNode;
                }
            }

            return decodedString.ToString();
        }
    }
}
