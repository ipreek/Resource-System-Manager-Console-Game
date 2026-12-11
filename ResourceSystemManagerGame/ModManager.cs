using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Text.Json;
using System.Text;


namespace RSM;

public interface IMod
{
    public string Name {get;set;}
    public string Version {get;set;}
    public void OnStart();
    public void PerTick();
}

public static class ModManager
{
    public static List<IMod> modList {get;set;} = new();
    public static Thread ModThread = new Thread(new ParameterizedThreadStart(threads.UpdateMods));
    public static void CheckModFolder()
    {
        string localDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string modPath = Path.Combine(localDataPath, "RSM", "Mods");
        
        string[] Files = Directory.GetFiles(modPath, "*.dll");

        foreach(string file in Files)
        {
            try{
            Assembly fileAss = Assembly.LoadFrom(file);
            var modTypes = fileAss.GetTypes().Where(t=>typeof(IMod).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface);

            foreach(var type in modTypes)
                {
                    if(Activator.CreateInstance(type) is IMod modInstance)
                    {
                        modInstance.OnStart();
                        modList.Add(modInstance);
                    }
                }
            }catch(Exception ex)
            {
                Console.WriteLine($"Mod loading error {file}: {ex.Message}");
            }
        }

        ModThread.Name = "ModThread";
        ModThread.Start();

    }
}
