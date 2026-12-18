using System;
using System.IO;
using System.IO.Pipelines;
using System.Reflection;
using System.Text.Json;
using System.Text.Unicode;
using System.Text.Encodings.Web;

namespace RSM;
public class OnFirstLaunch
{
    private static object _lock = new object();
    public static void CompareVersions()
    {
        Assembly ass = Assembly.GetExecutingAssembly();
        string[] filesAss = ass.GetManifestResourceNames();
        string assPath = ass.Location;
        
        string LocalDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string rsmPath = Path.Combine(LocalDataPath, "RSM", "Data");
        
        var option = new JsonSerializerOptions {WriteIndented = true,Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)};
        IEnumerable<string> fileInAss = filesAss.Where(s=>s.Contains(".json")).Where(s=>!s.Contains("save_0"));
        string[] directories = Directory.GetDirectories(rsmPath);

        
        foreach(string file in fileInAss)
        {
            
            Stream fileStream = ass.GetManifestResourceStream(file);
            using StreamReader readerInAss = new StreamReader(fileStream);
            
            string jsonTextFirst = readerInAss.ReadToEnd();

            string neededPath = default;

            
            
            bool ChangeIsNeeded = false;
            bool neededPathFinded = false;

            foreach(string directory in directories)
            {
                if(neededPathFinded==false){
                
                string[] files = Directory.GetFiles(directory);
                
                
                string fileInAssWithoutPath = "";
                
                if (file.Contains("settings"))
                {
                    fileInAssWithoutPath = file.Replace("ResourceSystemManagerGame.settings.", "");
                }else if (file.Contains("Locals"))
                {
                    fileInAssWithoutPath = file.Replace("ResourceSystemManagerGame.Locals.", "");
                }
                
                
                if (neededPath != default)
                {
                    
                    neededPathFinded = true;
                    break;
                }

                
                neededPath = files.FirstOrDefault(f => f.Contains(fileInAssWithoutPath));
                
                }
                
            }
            
            if(!file.Contains("resources.json")){

            Dictionary<string,string> dictInAss = JsonSerializer.Deserialize<Dictionary<string,string>>(jsonTextFirst);
            
            string version = dictInAss["mainVersion"];

            using StreamReader readerInFile = new StreamReader(neededPath);

            

            string secondJsonText = readerInFile.ReadToEnd();

            readerInFile.Close();


            Dictionary<string,string> dictInFile = JsonSerializer.Deserialize<Dictionary<string,string>>(secondJsonText);
            
            if (dictInFile.ContainsKey("mainVersion"))
            {
                if (dictInFile["mainVersion"] != dictInAss["mainVersion"])
                {
                    dictInFile["mainVersion"] = Setting.mainVersion;
                    ChangeIsNeeded = true;
                }
                else
                {
                    foreach(var str in dictInAss)
                    {
                        if (!dictInFile.ContainsKey(str.Key))
                        {
                            dictInFile.Add(str.Key, str.Value);
                            ChangeIsNeeded = true;
                        }
                    }
                }
            }
            else
            {
                foreach(var str in dictInAss)
                {
                    if (!dictInFile.ContainsKey(str.Key))
                    {
                        dictInFile.Add(str.Key, str.Value);
                    }

                    dictInFile["mainVersion"] = Setting.mainVersion;
                }
               ChangeIsNeeded = true;
            }

            if (ChangeIsNeeded)
            {
                string newJsonText = JsonSerializer.Serialize(dictInFile, option);
                lock(_lock){
                File.WriteAllText(neededPath, newJsonText);
                }
                }
            }else if (file.Contains("resources.json"))
            {
                List<ResourceConfig> listOfRes = JsonSerializer.Deserialize<List<ResourceConfig>>(jsonTextFirst);

                using StreamReader readerInFile = new StreamReader(neededPath);

                string secondJsonText = readerInFile.ReadToEnd();
                readerInFile.Close();

                List<ResourceConfig> listOfResInFile = JsonSerializer.Deserialize<List<ResourceConfig>>(secondJsonText);

                foreach(ResourceConfig resCon in listOfRes)
                {
                    if (!listOfResInFile.Exists(r => r.ID == resCon.ID))
                    {
                        listOfResInFile.Add(resCon);
                        ChangeIsNeeded = true;
                    }
                        PropertyInfo[] props = typeof(ResourceConfig).GetProperties();

                    for(int i = 0; i<listOfResInFile.Count; i++)
                    {
                        ResourceConfig resConInFile = listOfResInFile[i];
                        Type type = resConInFile.GetType();
                        var propsInFile = type.GetProperties();

                        foreach(PropertyInfo pInfo in props)
                        {
                            if (!propsInFile.Contains(pInfo))
                            {
                                listOfResInFile[i] = resCon;
                                ChangeIsNeeded = true;
                            }
                        }
                    }
                }

                if (ChangeIsNeeded)
                {
                    string newJsonText = JsonSerializer.Serialize(listOfResInFile, option);
                    lock(_lock){
                    File.WriteAllText(neededPath, newJsonText);
                    }
                }
                
            }
        }

    }
    public static void CreateJson()
    {
        string LocalDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string rsmDataPath = Path.Combine(LocalDataPath, "RSM", "Data");
        string modPath = Path.Combine(LocalDataPath, "RSM", "Mods");
        Assembly ass = Assembly.GetExecutingAssembly();
        string[] filesAss = ass.GetManifestResourceNames();
        if (!Directory.Exists(rsmDataPath))
        {
            Directory.CreateDirectory(rsmDataPath);
        }

        string locPath = Path.Combine(rsmDataPath, "Loc");
        if (!Directory.Exists(locPath))
        {
            Directory.CreateDirectory(locPath);
        }
        string setPath = Path.Combine(rsmDataPath, "Settings");
        if (!Directory.Exists(setPath))
        {
            Directory.CreateDirectory(setPath);
        }

        if (!Directory.Exists(modPath))
        {
            Directory.CreateDirectory(modPath);
        }
    
            foreach(string stream in filesAss)
            {
                if (stream.Contains("Locals"))
                {
                    Stream fileStream = ass.GetManifestResourceStream(stream);
                    StreamReader sr = new StreamReader(fileStream);
                    string jsonText = sr.ReadToEnd();
                    string fileName = stream.Replace("ResourceSystemManagerGame.Locals.", "");
                    string filePath = Path.Combine(locPath, fileName);
                    if(!File.Exists(filePath)){
                    File.WriteAllText(filePath, jsonText);}
                }else if (stream.Contains("settings"))
                {
                    Stream fileStream = ass.GetManifestResourceStream(stream);
                    StreamReader sr = new StreamReader(fileStream);
                    string jsonText = sr.ReadToEnd();
                    string fileName = stream.Replace("ResourceSystemManagerGame.settings.", "");
                    string filePath = Path.Combine(setPath, fileName);

                if (stream.Contains("config.json"))
                {
                    Dictionary<string,string> abomination = JsonSerializer.Deserialize<Dictionary<string,string>>(jsonText);

                    Setting.mainVersion = abomination["mainVersion"];
                }

                    if(!File.Exists(filePath)){
                    File.WriteAllText(filePath, jsonText);}
                }
            }
    }
}
