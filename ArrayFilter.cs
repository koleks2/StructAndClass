using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class ArrayFilter
    {
        public static int[] FilterArray(int[] original, int[] filter)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < original.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < filter.Length; j++)
                {
                    if (original[i] == filter[j])
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    result.Add(original[i]);
                }
            }

            return result.ToArray();
        }
    }
}