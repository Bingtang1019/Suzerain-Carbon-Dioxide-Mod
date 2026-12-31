















internal static class BuildInfo
{
    
    internal const string Version = "v1.10.2";

    



    internal static string AssemblyVersion3()
    {
        try
        {
            System.Version v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            return v == null ? "unknown" : v.ToString(3);
        }
        catch { return "unknown"; }
    }
}
