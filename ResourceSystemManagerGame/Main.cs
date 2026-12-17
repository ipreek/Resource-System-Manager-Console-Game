using System;

namespace RSM
{
    class Program
    {
        
        public static void Main()
        {
            Gameplay.ProgramIsRunning = true;
            Console.WriteLine("Loading...");

            OnFirstLaunch.CreateJson();
            OnFirstLaunch.CompareVersions();
            Setting.GetCon();
            ModManager.CheckModFolder();
            object startlangs = (object)Setting.StartLang;
            Loc.GetLoc(startlangs);
            Setting.GetResources();
            
            
            Gameplay.Start();
        }
    }
}
