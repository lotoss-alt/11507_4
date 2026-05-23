using System;
using System.Text;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        string t = Console.ReadLine();

        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t)) return;
        
        StringBuilder p = new StringBuilder(s.Length);
        
        bool takeFromS = true;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == t[i])
            {
                p.Append(s[i]);
            }
            else
            {
                if (takeFromS)
                {
                    p.Append(s[i]);
                }
                else
                {
                    p.Append(t[i]);
                }
                
                takeFromS = !takeFromS; 
            }
        }
        
        if (!takeFromS)
        {
            Console.WriteLine("impossible");
        }
        else
        {
            Console.WriteLine(p.ToString());
        }
    }
}