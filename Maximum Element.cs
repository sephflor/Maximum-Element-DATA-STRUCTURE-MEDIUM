using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'getMax' function below.
     *
     * The function is expected to return an INTEGER_ARRAY.
     * The function accepts STRING_ARRAY operations as parameter.
     */

    public static List<int> getMax(List<string> operations)
    {
        List<int> result = new List<int>();
        Stack<int> stack = new Stack<int>();
        Stack<int> maxStack = new Stack<int>();
        
        foreach (string operation in operations) {
            string[] parts = operation.Split(' ');
            int type = int.Parse(parts[0]);
            
            if (type == 1) {
                // Push operation
                int value = int.Parse(parts[1]);
                stack.Push(value);
                
                if (maxStack.Count == 0 || value >= maxStack.Peek()) {
                    maxStack.Push(value);
                }
            } else if (type == 2) {
                // Delete operation
                if (stack.Count > 0) {
                    int removed = stack.Pop();
                    if (maxStack.Count > 0 && removed == maxStack.Peek()) {
                        maxStack.Pop();
                    }
                }
            } else if (type == 3) {
                // Print maximum operation
                if (maxStack.Count > 0) {
                    result.Add(maxStack.Peek());
                }
            }
        }
        
        return result;
    }

    }

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<string> ops = new List<string>();

        for (int i = 0; i < n; i++)
        {
            string opsItem = Console.ReadLine();
            ops.Add(opsItem);
        }

        List<int> res = Result.getMax(ops);

        textWriter.WriteLine(String.Join("\n", res));

        textWriter.Flush();
        textWriter.Close();
    }
}
