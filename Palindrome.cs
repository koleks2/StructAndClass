using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Palindrome
    {
        public static bool IsPalindrome(int number)
        {
            string text = number.ToString();
            string reversed = "";

            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }

            return text == reversed;
        }
    }
}