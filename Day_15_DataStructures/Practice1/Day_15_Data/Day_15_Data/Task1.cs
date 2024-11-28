using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_15_Data
{
    public class Task1
    {
        public static bool BalancingBrackets(string input)
        {
            
            var brackets = new Dictionary<char, char>();
            brackets.Add(')', '(');
            brackets.Add('}', '{');
            brackets.Add(']', '[');

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < input.Length; i++)
            {
                if (brackets.ContainsValue(input[i]))
                {
                    stack.Push(input[i]);
                }
                if (brackets.ContainsKey(input[i]))
                {
                    if (stack.Count > 0)
                        if (stack.Peek() == brackets[input[i]])
                        {
                            stack.Pop();
                        }
                        else
                        {
                            return false;
                        }

                    else
                    {
                        return false;
                    }
                }
            }

            if (stack.Count == 0)
                return true;
            return false;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(BalancingBrackets("({([])}"));
        }
    }
}
