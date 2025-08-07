using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCI312_FinalProject
{
    public class CharacterFrequency
    {
        private char character;
        private int frequency;

        //Constructor specifying that objects initialized require parameter of character but set frequency to 0
        public CharacterFrequency(char character, int frequency = 0)
        {
            this.character = character;
            this.frequency = frequency;
        }

        //Only getters for character and frequency as they are never changed beyone initialization and increment
        public char GetCharacter()
        {
            return character;
        }

        public int GetFrequency()
        {
            return frequency;
        }

        //Increment frequency integer when called
        public void increment()
        {
            frequency++;
        }
    }
}
