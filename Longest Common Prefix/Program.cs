using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Longest_Common_Prefix
{
    public class Solution
    {
        public string LongestCommonPrefix(string[] strs)
        {
            string first = strs[0];
            for (int i = 0; i < first.Length; i++)
            {
                char current = first[i];
                for (int j = 1; j < strs.Length ; j++)
                {
                    if (i == strs[j].Length || strs[j][i] != current)
                    {
                        return first.Substring(0, i);
                    }
                }
            }
            return first;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = { "flower", "flow", "flight"};
            Solution s = new Solution();
            string result = s.LongestCommonPrefix(input);
            Console.WriteLine(result);
        }
    }
}
