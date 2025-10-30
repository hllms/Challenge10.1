namespace Challenge10._1
{
    public class Program
    {
        public static String FindAdditionalLetter(string s, string t)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (s.Contains(t[i]))
                {
                    continue;
                }
                else
                {
                    return t[i].ToString();
                }           
            }
            // Add a return statement to handle all code paths
            return string.Empty;
        }

        static void Main(string[] args)
        {
            string s = "";
            string t = "Y";
            Console.WriteLine(FindAdditionalLetter(s, t));
        }
        
    }
}
