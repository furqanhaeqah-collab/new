using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Week_8.Task2
{
    public class Card
    {
        private int value;
        private int suite;
        public Card(int value, int suite)
        {
            this.value = value;
            this.suite = suite;
        }
        public string getSuiteAsString()
        {
            if (suite == 1)
            {
                return "Ace";
            }
            else if(suite == 2)
            {
                return "One";
            }
            else if (suite == 3)
            {
                return "Two";
            }
            else if (suite == 4)
            {
                return "Three";
            }
            else if(suite == 5)
            {
                return "Four";
            }
            else if (suite == 6)
            {
                return "Five";
            }
            else if (suite == 7)
            {
                return "Six";
            }
            else if (suite == 8)
            {
                return "Seven";
            }
            else if (suite == 9)
            {
                return "Eight";
            }
            else if (suite == 10)
            {
                return "Nine";
            }
            else if (suite == 11)
            {
                return "Ten";
            }
            else if (suite == 12)
            {
                return "Jack";
            }
            else if (suite == 13)
            {
                return "Queen";
            }
            else if (suite == 14)
            {
                return "King";
            }
            return "";
        }
        public string getValueAsString()
        {
            if (value == 1)
            {
                return "Hearts";
            }
            else if (value == 2)
            {
                return "Diamonds";
            }
            else if (value == 3)
            {
                return "Clubs";
            }
            else if (value == 4)
            {
                return "Spades";
            }
            return "";
        }
        public string ToStringCard()
        {
            return getSuiteAsString() + " of " + getValueAsString();
        }
    }
}
