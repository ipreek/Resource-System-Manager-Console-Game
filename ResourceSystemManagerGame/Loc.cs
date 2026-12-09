using System;
using System.IO;
using System.Text.Json;
using System.Reflection;
using System.Security.AccessControl;

namespace RSM;

public class Loc
{
    public static Dictionary<string, string> Dict = new Dictionary<string, string>();

    public static void GetLoc(object language)
    {
        object[] langArr = (object[])language;
        object langObj = langArr[0];
        string lang = (string)langObj;
        string LocalApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string rsmDataPath = Path.Combine(LocalApplicationData, "RSM", "Data", "Loc");
        string resName = Path.Combine(rsmDataPath, $"{lang}.json");

        if(!File.Exists(resName))
        {
            Console.WriteLine(Loc.Dict["loc_error"]);
            return;
        }
        using StreamReader reader = new StreamReader(resName);
        string jsonText = reader.ReadToEnd();

        Dict = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonText) ?? new Dictionary<string, string>();
        SetStartLang(lang);
        Console.WriteLine(Loc.Dict["loc_succ"]);
    }

    public static void SetStartLang(string lang)
    {
        string LocalApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string rsmDataPath = Path.Combine(LocalApplicationData, "RSM", "Data", "Settings");
        string resName = Path.Combine(rsmDataPath, $"config.json");

        string alldata = File.ReadAllText(resName);

        Dictionary<string, string> localdict = JsonSerializer.Deserialize<Dictionary<string,string>>(alldata);
        localdict["startLang"] = lang;
        var options = new JsonSerializerOptions {WriteIndented = true};
        string jsonText = JsonSerializer.Serialize<Dictionary<string,string>>(localdict,options);

        File.WriteAllText(resName, jsonText);
    }

}
