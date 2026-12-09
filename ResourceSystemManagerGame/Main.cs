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
            object[] startlangs = {Setting.StartLang};
            Loc.GetLoc(startlangs);
            Setting.GetResources();
            Console.WriteLine("Loading...");

            Gameplay.Start();
        }
    }
}
