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

    public string ModDataFileName {get;set;}
}

public static class ModManager
{
    public static object _lock = new object();
    public static List<IMod> modList {get;set;} = new();
    public static Thread ModThread = new Thread(new ParameterizedThreadStart(threads.UpdateMods));
    public static void CheckModFolder()
    {
        string localDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string modPath = Path.Combine(localDataPath, "RSM", "Mods");
        
        string[] Files = Directory.GetDirectories(modPath);
        var options = new JsonSerializerOptions {WriteIndented = true};
        foreach(string folder in Files)
        {
            string[] filesInModFolder = Directory.GetFiles(folder);

            foreach(string fileInModFolder in filesInModFolder)
            {
                if (fileInModFolder.Contains(".dll"))
                {
                    try
                    {
                        Assembly modAssembly = Assembly.LoadFrom(fileInModFolder);
                        var modTypes = modAssembly.GetTypes().Where(t=>typeof(IMod).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface);

                        foreach (var type in modTypes)
                        {
                            if(Activator.CreateInstance(type) is IMod modInstance)
                            {
                                modInstance.OnStart();
                                modList.Add(modInstance);
                            }
                        }
                    }catch(Exception ex)
                    {
                        Console.WriteLine($"Mod Loading Error ({fileInModFolder}: {ex.Message})");
                        Console.ReadLine();
                    }
                }else if (fileInModFolder.Contains(".json"))
                {
                    string DataPath = Path.Combine(localDataPath, "RSM", "Data");

                    string[] dataFolders = Directory.GetDirectories(DataPath);
                    string targetFile = "";

                    foreach(string dataFolder in dataFolders)
                    {
                        bool IsFinded = false;
                        string[] filesInFolder = Directory.GetFiles(dataFolder);
                        if(IsFinded==false){
                        foreach(string fileInFolder in filesInFolder)
                        {
                            string fileWithouPath = fileInFolder.Replace(dataFolder, "");
                            string modWithoutPath = fileInModFolder.Replace(folder, "");

                            if(fileWithouPath==modWithoutPath){
                                targetFile = fileInFolder;
                                IsFinded = true;
                                break;
                            }
                            }
                        }
                        else
                        {
                            break;
                        }

                    }

                    string jsonText = "";

                    if (targetFile.Contains("Loc")&&!targetFile.Contains("resources.json") ||targetFile.Contains("config.json")&&!targetFile.Contains("resources.json"))
                    {

                        using StreamReader reader = new StreamReader(targetFile);
                        using StreamReader reader1 = new StreamReader(fileInModFolder);

                        string textForTarget = reader.ReadToEnd();
                        string textForMod = reader1.ReadToEnd();

                        Console.WriteLine(targetFile);
                        Console.WriteLine(fileInModFolder);
                        Console.ReadLine();

                        Dictionary<string,string> getDict = JsonSerializer.Deserialize<Dictionary<string,string>>(textForTarget);

                        Dictionary<string,string> getModDict = JsonSerializer.Deserialize<Dictionary<string,string>>(textForMod);

                        foreach(var modObj in getModDict)
                        {
                            
                            if (getDict.ContainsKey((string)modObj.Key))
                            {
                                getDict[(string)modObj.Key] = (string)modObj.Value;
                            }
                            else
                            {
                                getDict.Add((string)modObj.Key, (string)modObj.Value);
                            }
                        }

                        string jsonString = JsonSerializer.Serialize<Dictionary<string,string>>(getDict, options);
                        jsonText = jsonString;
                    }else if (targetFile.Contains("resources.json"))
                    {
                        using StreamReader reader = new StreamReader(targetFile);
                        using StreamReader reader1 = new StreamReader(fileInModFolder);

                        string textForTarget = reader.ReadToEnd();
                        string textForMod = reader1.ReadToEnd();

                        List<ResourceConfig> getDict = JsonSerializer.Deserialize<List<ResourceConfig>>(textForTarget);
                        List<ResourceConfig> getModDict = JsonSerializer.Deserialize<List<ResourceConfig>>(textForMod);

                        foreach(var res in getModDict)
                        {
                            if (getDict.Exists(r=>r.ID==res.ID))
                            {
                                int hahaStupidResource = getDict.FindIndex(r=>r.ID==res.ID);
                                getDict[hahaStupidResource] = res;
                            }else{
                            getDict.Add(res);
                            }
                        }

                        string jsonString = JsonSerializer.Serialize<List<ResourceConfig>>(getDict, options);
                        jsonText = jsonString;
                    }

                    lock (_lock)
                    {
                        File.WriteAllText(targetFile, jsonText);
                    }
                }
            }
        }

        ModThread.Name = "ModThread";
        ModThread.Start();

    }
}
