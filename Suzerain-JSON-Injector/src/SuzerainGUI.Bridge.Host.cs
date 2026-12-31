using System;

namespace SuzerainTrainer
{
    















    public static class ModBridgeHost
    {
        private static string _sourceVersion = "";

        



        public static string SourceVersion
        {
            get { return _sourceVersion; }
            set { _sourceVersion = value ?? ""; }
        }

        
        public static string SourceVersionText()
        {
            return _sourceVersion.Length == 0 ? "unknown" : _sourceVersion;
        }

        
        public static string TrainerSourceText()
        {
            return "Suzerain 修改器 v" + SourceVersionText();
        }

        
        public static string InjectorSourceText()
        {
            return "SuzerainInjector/" + SourceVersionText();
        }
    }
}
