public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string s, string str) =>
         s.Substring(s.IndexOf(str) + str.Length, s.Length - (s.IndexOf(str) + str.Length));
    

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string masterString, string strBefore, string strAfter) =>
        masterString.Substring(masterString.IndexOf(strBefore) + strBefore.Length, masterString.IndexOf(strAfter) - (masterString.IndexOf(strBefore) + strBefore.Length));
    
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string masterString) =>
        masterString.SubstringAfter(": ");

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string masterString) =>
        masterString.SubstringBetween("[", "]");
}