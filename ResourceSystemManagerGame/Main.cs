using System;

namespace RSM
{
    class Program
    {
        
        public static void Main()
        {
            Gameplay.ProgramIsRunning = true;
            OnFirstLaunch.CreateJson();
            Setting.GetCon();
            Loc.GetLoc(Setting.StartLang);
            Setting.GetResources();
            Console.WriteLine("Loading...");

            Gameplay.Start();
        }
    }
}
