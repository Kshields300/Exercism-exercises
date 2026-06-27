static class LogLine
{
    public static string Message(string logLine)
    {
        int foundIndex = logLine.IndexOf(": ");
        return logLine.Substring(foundIndex + 1).Trim();
        //throw new NotImplementedException("Please implement the (static) LogLine.Message() method");
    }

    public static string LogLevel(string logLine)
    {
        int foundIndex = logLine.IndexOf(": ");
        return logLine.Substring(0, foundIndex).Trim('[', ']').ToLower();
        //throw new NotImplementedException("Please implement the (static) LogLine.LogLevel() method");
    }

    public static string Reformat(string logLine)
    {
        string strMessage = Message(logLine);
        string strLevel = LogLevel(logLine);

        return strMessage + " (" + strLevel + ")";
        //throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
    }
}
