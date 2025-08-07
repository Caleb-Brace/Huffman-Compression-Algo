using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCI312_FinalProject
{
    class Program
    {
        static void Main(string[] args)
        {   
            //Specify the text file input, placed debug folder so path doesn't need to be specified. Auto-closes after string stored.
            try
            {
                string contents = File.ReadAllText(args[0]);

                CharacterFrequency[] charFrequency = new CharacterFrequency[256];

                //Itterate through the length of the charFrequency array, casting the itterator i as a char to initalize
                //CharacterFrequency objects at the corresponding index
                for (int i = 0; i < charFrequency.Length; i++)
                {
                    charFrequency[i] = new CharacterFrequency((char)i);
                }

                //Taking the int representation of each character in text file, we specifiy the index of the object to call increment upon
                foreach (int character in contents)
                {
                    charFrequency[character].increment();
                }

                //Initialize a new list to hold the characters that have occured
                List<CharacterFrequency> frequencyList = new List<CharacterFrequency>();

                //Itterate through each CharacterFrequency object and write the character and frequency by overloaded ToString method
                foreach (CharacterFrequency character in charFrequency)
                {
                    if (character.GetFrequency() != 0)
                    {
                        frequencyList.Add(character);
                    }
                }

                //This builds the huffman tree and uses the returned value as the root node
                HuffmanNode rootNode = HuffmanNode.BuildTree(frequencyList);

                Dictionary<char, string> huffmanCodes = new Dictionary<char, string>();

                //Populate the dictionary with codes using the rootNode as the beginning traversal point and a blank string for
                //Appending 0 and 1 as we move down the tree
                HuffmanNode.GenerateHuffmanCode(huffmanCodes, rootNode, "");

                string encodedResult = HuffmanNode.textEncoder(huffmanCodes, contents);
                Console.WriteLine($"Encoded Values: \n {encodedResult} \n");

                string decodedResult = HuffmanNode.textDecoder(rootNode, encodedResult);
                Console.WriteLine($"Decoded Values: \n {decodedResult}");

            } catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message} \n Please verify the correct file name is provided");

                return;
            }
            
           
        }
    }
}
