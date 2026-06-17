using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;
using System.Windows.Forms;

namespace SnakeGame
{
    internal class Input
    {
        private static Hashtable KeyTable = new Hashtable(); // Declaring a hashtable to use for inputs
        
        public static bool KeyPress(Keys key)
        {
            if (KeyTable[key] == null)
            {
                return false; //checking if hashtable is empty
            }
            return (bool)KeyTable[key];
        }
        public static void ChangeState(Keys key, bool state)
        {
            KeyTable[key] = state;
        }
    }
}
