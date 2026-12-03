using System;
using System.Collections.Generic;
using System.Text;

namespace StructAndClass
{
    internal class Reservoir
    {
        public double Volume { get; set; }
        public string Material { get; set; }
        public double CurrentAmount { get; set; }

        public Reservoir(double volume)
        {
            Volume = volume;
            Material = "Steel";
            CurrentAmount = 0;
        }

        public Reservoir(double volume, string material)
        {
            Volume = volume;
            Material = material;
            CurrentAmount = 0;
        }

        public Reservoir(double volume, string material, bool isFull)
        {
            Volume = volume;
            Material = material;
            if (isFull)
            {
                CurrentAmount = volume;
            }
            else
            {
                CurrentAmount = 0;
            }
        }

        public void Fill(double amount)
        {
            if (CurrentAmount + amount > Volume)
            {
                double extra = (CurrentAmount + amount) - Volume;
                CurrentAmount = Volume;
                Console.WriteLine("Overflow! Extra: " + extra);
            }
            else
            {
                CurrentAmount += amount;
                Console.WriteLine("Filled. Current: " + CurrentAmount + "/" + Volume);
            }
        }

        public void Empty()
        {
            CurrentAmount = 0;
            Console.WriteLine("Reservoir is empty.");
        }

        public void Empty(double amount)
        {
            if (amount >= CurrentAmount)
            {
                CurrentAmount = 0;
                Console.WriteLine("Reservoir is empty.");
            }
            else
            {
                CurrentAmount -= amount;
                Console.WriteLine("Drained. Current: " + CurrentAmount + "/" + Volume);
            }
        }
    }
}