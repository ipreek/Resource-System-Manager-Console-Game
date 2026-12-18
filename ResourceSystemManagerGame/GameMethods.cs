using System;
using System.Collections;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Threading;
using System.Reflection;
using System.Text.Json;
using System.IO;
using System.Runtime.InteropServices;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
namespace RSM;

public static class GameMethods
{
    public static int ammountMultiply;
    public static float xpMultiply;
    public static float spendMultiply;
    public static int cashAmount;
    public static int buildFactor;

    public static Player CurrentPlayer = null;

    private static object[] nullArr = {};

    public static void GetPlayer(out Player player)
    {
        player = CurrentPlayer;
    }

    public static bool IsOnlySpaces(string str)
    { 
        int spacesAmmount = 0;
        try{
        foreach (char ch in str)
        {
            if (ch==' ')
            {
                spacesAmmount++;
            }
        }}catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        if (spacesAmmount == str.Length)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static Player? Menu()
    {
        List<IRenderable> mainMenuList = UserInterface.MainMenu;
        IRenderable[] mainMenuArr = mainMenuList.ToArray<IRenderable>();

        UiList<TextLabel> menuList = new UiList<TextLabel>(1, mainMenuArr);
        menuList.Move(out IButton selected);

        selected.OnClick(out object player);

        if (player != null){
            return (Player)player;
        }

        return null;
        }

    public static void UpdateLog()
    {
        List<TextLabel> listOfLog = new();
        List<UiList<TextLabel>> LogList = new();
        int index = 0;

        foreach(var str in Loc.Dict)
        {
            if(str.Key == $"log_{index}")
            {
                TextLabel tl = new(str.Key);
                listOfLog.Add(tl);
                Button nextB = new("next", null, nullArr);
                Button prevB = new("prev", null, nullArr);
                Button exitB = new("exit_button", null, nullArr);
                UiList<TextLabel> ui = new(2 ,tl, prevB, nextB, exitB);
                LogList.Add(ui);
                index++;
            }
        }

        int i = 0;
       

            while(true){
                
            LogList[i].Move(out IButton butt);

            if (butt.Text == Loc.Dict["next"]&&i<LogList.Count-1)
            {
                    i++;
            }else if (butt.Text == Loc.Dict["next"] && i == LogList.Count - 1)
            {
                    i=0;
            }else if (butt.Text == Loc.Dict["prev"] && i != 0)
            {
                    i--;
            }else if(butt.Text == Loc.Dict["prev"] && i == 0)
            {
                    i=LogList.Count-1;
            }else if(butt.Text == Loc.Dict["exit_button"])
            {
                break;
            }

            }
    }

    public static void ChangeLang()
    {
        TextLabel langMenu = new TextLabel("choose_lang");
        int index = 1;
        var ass = Assembly.GetExecutingAssembly();
        string[] stream = ass.GetManifestResourceNames();
        string title = "";
        List<TextLabel> listOfElements = new();
        List<string> files = new();
        listOfElements.Add(langMenu);
        foreach(string str in stream)
        {
            if(str.Contains("Locals")){
            using Stream? fstr = ass.GetManifestResourceStream(str);
            StreamReader sr = new StreamReader(fstr);
            string str11 = sr.ReadToEnd();
            Dictionary<string, string> jsonstr = JsonSerializer.Deserialize<Dictionary<string,string>>(str11);
            title = jsonstr["title"];
            Action<object> changelang = Loc.GetLoc;

            string fileName = str.Replace("ResourceSystemManagerGame.Locals.", "");
            fileName = fileName.Replace(".json", "");
            object[] info = [fileName];

            Button lang = new Button("title_ph", changelang,info,()=>title);
            listOfElements.Add(lang);
            files.Add(str);
            index++;}
        }
        Button exitButt = new Button("exit_button", null, nullArr);
        listOfElements.Add(exitButt);
        TextLabel[] arrayOfLang = listOfElements.ToArray();
        UiList<TextLabel> chooseLang = new UiList<TextLabel>(1,arrayOfLang);

        chooseLang.Move(out IButton button);

        button.OnClick(out object obj);

        return;
    }

    public static Player NewGame()
    {
        InputField newCharName = new InputField("new_char_name", out object Name);
        Name = (string)Name;
        #if !DEBUG
        Console.Clear();
        #endif
        newCharName.Render();
        
        Player player = new Player();
        string? lastId = Gameplay.GetId(out lastId) ? lastId : null;
        string Id;
        if (lastId != null){
        Int32.TryParse(lastId, out int intId);    
        intId++;
        Id = intId.ToString();
            }
            else
            {
                Id = "1";
            }
        try{
#pragma warning disable CS8601 // Possible null reference assignment.
                player.Name = (string)newCharName.Input;
#pragma warning restore CS8601 // Possible null reference assignment.
                player.ID = Id;
        return player;
        }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }

    public static void Waiting(Player player)
    {
        Thread.Sleep(700);
        Gameplay.Update(player);
    }

    public static void Info(object obj)
    {   
            Player player = (Player)obj;
            IEnumerable<Building> buildings = player.GetBuildings();
            int index1 = 0;
            int index2 = 0;
            List<TextLabel> listOfElements = new List<TextLabel>();

            Func<object>[] paramList = {()=>player.Name, ()=> player.ID, ()=>player.Level, ()=>player.Expirience, ()=>player.GetXpCapForPlayer(), ()=>player.Money};

            TextLabel title = new TextLabel("info_title",true, paramList);
            TextLabel storageTitel = new TextLabel("msg_storage");
            listOfElements.Add(title);
            listOfElements.Add(storageTitel);
            foreach(var key in player.Storage.Keys)
            {
                var r = key;
                Func<object>[] resParamList = {()=>r.Name, ()=>player.Storage[r], ()=>r.Price};
                TextLabel resLabel = new TextLabel("res_list",true, resParamList);
                listOfElements.Add(resLabel);
                if(index1 %2 == 0)
            {
                resLabel.Text = resLabel.Text + "\n";
            }
                index1++;
            }

            TextLabel bList = new TextLabel("building_list");
            listOfElements.Add(bList);

            foreach (var b in buildings)
            {
                Func<object>[] bParamList = {()=>index2+1, ()=>b.ProduceType.BuildName, ()=>b.Name, ()=>b.Level, ()=>b.Expirience, ()=>b.GetXpCapForBuild(), ()=>b.ProduceType.Name};
                TextLabel bLabel = new TextLabel("build_in_list",true,bParamList);
                if (b.ProduceType.IsProducable == true)
                {
                    foreach(Resource resource in b.ProduceType.ResourceProducedFrom){
                    bLabel.Text = bLabel.Text + String.Format(Loc.Dict["consumed_res"], resource.Name);
                    }
                }
                listOfElements.Add(bLabel);
                index2++;
            }

            Button exitButt = new Button("exit_button",null,nullArr);
            listOfElements.Add(exitButt);

            TextLabel[] ArrayOE = listOfElements.ToArray();

            UiList<TextLabel> uiList = new UiList<TextLabel>(1,ArrayOE);
            uiList.Move(out IButton exit);

            exit.OnClick(out object someShit);
        }

    public static void BuyBuilding(object obj)
    {
        object[] listOfParams = (object[])obj;
        Player player = (Player)listOfParams[0];
        Resource resType = (Resource)listOfParams[1];
        float Price = (float)listOfParams[2];
        #if !DEBUG
        Console.Clear();
        #endif
        InputField buildNewName = new InputField("build_new_name", out object buildName);

        buildNewName.Render();

        string name = (string)buildNewName.Input;
        if (name != ""){
        Factory factory = new Factory(resType, name, player);
        player.RemoveMoney(Price);
        player.AddBuilding(factory);
        factory.TotalSpending += Price;
        }
        else
        {
            Factory factory = new Factory(resType, "Default", player);
            player.RemoveMoney(Price);
            player.AddBuilding(factory);
            factory.TotalSpending += Price;
        }
    }
    
    public static void Build(object obj)
    {
        Player player = (Player)obj;
        #if !DEBUG
        Console.Clear();
        #endif

        List<TextLabel> listofElements = new();
        TextLabel money = new TextLabel("money_ammount", true,()=>player.Money);
        TextLabel selectBuild = new TextLabel("select_build");
        listofElements.Add(money);
        listofElements.Add(selectBuild);
        List<Resource> resEnum = Resource.ResourceList;
        foreach(Resource res in resEnum)
        {
           Action<object> action = BuySelectedBuilding;
           object price = res.ProducePrice*buildFactor+res.Price*buildFactor;
           object[] paramListIn = {player, res, price};
           object[] paramList = {paramListIn};
           Func<object>[] paramForText = {()=>res.BuildName,()=> price};
           Button bInBuyList = new Button("build_in_buy_list",action, paramList,paramForText);
           listofElements.Add(bInBuyList);
        }

        Button exitButt = new Button("exit_button", null,nullArr);
        listofElements.Add(exitButt);
        List<TextLabel> listOfBuild = listofElements;
        TextLabel[] arrayOE = listofElements.ToArray();

        

        UiList<TextLabel> bUiBuy = new UiList<TextLabel>(2,arrayOE);
        bUiBuy.Move(out IButton button);

        button.OnClick(out object smm);

}

public static void BuySelectedBuilding(object obj)
    {
        object[] listOFBParams = (object[])obj;

        Player player = (Player)listOFBParams[0];
        Resource resType = (Resource)listOFBParams[1];
        float Price = (float)listOFBParams[2];
        List<TextLabel> ui = new();

        object resTypeFactor = resType.Factor*GameMethods.ammountMultiply;
        Func<object>[] paramList = {()=>resType.BuildName,()=>Price,()=>resType.BuildName, ()=>resTypeFactor};
        TextLabel title = new("build_params", true, paramList);
        ui.Add(title);
        if(resType.IsProducable == true)
        { 
            TextLabel producedfromTitle = new("build_produced_params");
            ui.Add(producedfromTitle);
            foreach(Resource product in resType.ResourceProducedFrom)
            {   
                object productFactor = product.Factor*spendMultiply*ammountMultiply;
                TextLabel param0 = new("res_produced_params", ()=>product.Name, ()=>productFactor);
                ui.Add(param0);
            }
        }
        Action<object> transAct = BuyBuilding;
        object[] paramlistIn = {player, resType, Price};
        object[] paramlist = {paramlistIn};
        object[] listForConf = {paramlist, transAct};
        object[] playerArr = {player};

        Action<object,object> conf = Confirmation;
        Action<object> act = Build;
        Button confB = new("build", conf, listForConf);
        Button exitB = new("exit_button", act, playerArr);

        ui.Add(confB);
        ui.Add(exitB);

        UiList<TextLabel> uiList = new(1, ui.ToArray());
        uiList.Move(out IButton b);

        b.OnClick(out object obj1);
    }

    public static void SellResources(object obj)
    {
        Player player = (Player)obj;
        #if !DEBUG
        Console.Clear();
        #endif
        bool IsSell = false;
        IDictionary<Resource, int> playerStorage = player.Storage;
        foreach(var res in playerStorage)
        {
            if(res.Value != 0)
            {
                IsSell = true;
            }
        }
        List<TextLabel> sellList = new List<TextLabel>();
        if(IsSell == true){
        
        TextLabel succSellLabel = new TextLabel("succ_sell");
        sellList.Add(succSellLabel);
        foreach(var res in playerStorage)
        {
            player.RemoveResource(res.Key, res.Value);
            player.AddMoney(res.Key.Price*res.Value);
            if (res.Value != 0){
            if (res.Value != 1 && res.Value != 11 && (res.Value-1)%10!=0){
            TextLabel resLabel = new TextLabel("sell_res", ()=>res.Value, ()=>res.Key.GenName, ()=>res.Key.Price*res.Value);
            sellList.Add(resLabel);
            }
            else
            {
                TextLabel resLabel = new TextLabel("sell_res", ()=>res.Value, ()=>res.Key.Name, ()=>res.Key.Price*res.Value);
                sellList.Add(resLabel);
            }}
        }
        #if !DEBUG
        (int Left, int Top) CursorPos = Console.GetCursorPosition();
        Console.SetCursorPosition(CursorPos.Left-2, CursorPos.Top);
        Console.Write("!");
        #endif
        TextLabel moneyCount = new TextLabel("money_sell_count", ()=>player.Money);
        sellList.Add(moneyCount);
        }
        else
        {
            TextLabel notSell = new TextLabel("not_sell");
            sellList.Add(notSell);
        }
        Button exit = new Button("exit_button",null,nullArr);
        sellList.Add(exit);
        TextLabel[] sellArray = sellList.ToArray();
        UiList<TextLabel> uiList = new UiList<TextLabel>(sellArray.Length ,sellArray);
        uiList.Move(out IButton button);

    }

    private static void SellChoosedBuilding(object obj)
    {
        object[] paramlist = (object[])obj;
        Player player = (Player)paramlist[0];
        Building build = (Building)paramlist[1];
        #if !DEBUG
        Console.Clear();
        #endif
        float Price = build.ProduceType.Price*buildFactor*(build.Level*xpMultiply);
        player.RemoveBuilding(build);
        player.AddMoney(Price);

        TextLabel bSell = new TextLabel("sell_build", ()=>build.ProduceType.BuildName, ()=>build.Name, ()=>Price);
        TextLabel moneyCount = new TextLabel("money_sell_coun", ()=>player.Money);
        Button exit = new Button("exit_button", null,nullArr);

        UiList<TextLabel> sellOut = new(1,bSell, moneyCount, exit);
        sellOut.Move(out IButton button);
    }

    public static void SellBuilding(object obj)
    {
        #if !DEBUG
        Console.Clear();
        #endif
        Player player = (Player)obj;
        List<Building> buildingList = player.GetBuildings();

        List<TextLabel> buildListForSell = new();
        TextLabel selectBuild = new("select_build_sell");
        buildListForSell.Add(selectBuild);

        foreach (Building b in buildingList)
        {
            Action<object, object> action = Confirmation;
            object[] paramList = {player, b};
            Action<object> transferedAction = SellChoosedBuilding;
            object[] paramListIn = {paramList};
            object[] arrForSell = {paramListIn, transferedAction};
            Func<object>[] paramForText = {()=>b.ProduceType.BuildName, ()=>b.Name, ()=>b.Level, ()=>b.TotalIncome, ()=>b.TotalSpending, ()=>b.TotalProfit};
            Button bInSellList = new("build_in_sell_list",action,arrForSell,paramForText);
            buildListForSell.Add(bInSellList);
        }
        Button exit = new("exit_button", null, nullArr);
        buildListForSell.Add(exit);

        TextLabel[] buildArrayForSell = buildListForSell.ToArray();

        UiList<TextLabel> bSellList = new(1,buildArrayForSell);

        bSellList.Move(out IButton button);

        button.OnClick(out object ob);

    }

    public static void Confirmation(object objects, object delegat)
    {
        object[] objectArr = (object[])objects;

        TextLabel areyousure = new("sure_qu");

        Action<object> action = (Action<object>)delegat;
        Button ye = new("yes",action, objectArr);
        Button n = new("no", null, nullArr);

        UiList<TextLabel> yeOrN = new(2,areyousure, ye,n);
        yeOrN.Move(out IButton button);

            button.OnClick(out object ob);
    }

    public static void Sell(object obj)
    {
            #if !DEBUG
            Console.Clear();
            #endif
            Player player = (Player)obj;
            object[] objArr = {player};
            TextLabel chooseItem = new("choose_sell_item");
            Action<object> SB = SellBuilding;
            Action<object> SR = SellResources;
            Button buildItem = new("build_sell", SB, objArr);
            Button resItem = new("res_sell", SR, objArr);
            Button exit = new("exit_button",null,nullArr);

            UiList<TextLabel> uiList = new(3,chooseItem, buildItem, resItem, exit);
            uiList.Move(out IButton button);

            button.OnClick(out object ob);
        
    }

    public static Player ConfirmLoad(object obj)
    {
        Player player = null;
        playerCopy pC = (playerCopy)obj;
        object[] objArrpC = {pC};
        object[] objArr = {objArrpC, DeleteFile};
        TextLabel title = new("player_in_load", ()=>pC.Name, ()=>pC.ID, ()=>pC.SaveDate);
        Func<object, Player> LoadP = SaveAndLoad.Load;
        Action<object, object> deleteP = Confirmation;
        Button loadButt = new("load", LoadP, objArrpC);
        Button deleteButt = new("delete", deleteP, objArr);
        Button returnButt = new("return",null,nullArr);

        UiList<TextLabel> uiList = new(3,title, loadButt, deleteButt, returnButt);
        uiList.Move(out IButton button);

        button.OnClick(out object ob);

        if (ob != null)
        {
            return (Player)ob;
        }

        return player;
    }

    public static void DeleteFile(object obj)
    {
        playerCopy pC = (playerCopy)obj;

        List<playerCopy> playerCopies = SaveAndLoad.LoadAllFiles();

        string filePath = String.Format("save_{0}.json",pC.ID);
        string dataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string combinedPath = Path.Combine(dataPath, "RSM", "saves", filePath);

        File.Delete(combinedPath);
    }

    public static Player? Load()
    {
        #if !DEBUG
        Console.Clear();
        #endif
        IList<playerCopy> loadList = SaveAndLoad.LoadAllFiles();
        List<TextLabel> fileList = new();
        if (loadList.Count != 0){
            TextLabel chooseText = new("choose_load");
            fileList.Add(chooseText);
            Player player = null;
            foreach(playerCopy pC in loadList)
            {
                object[] arrForFunc = {pC};
                Func<object, Player> func = ConfirmLoad;
                Button fileForLoad = new("player_in_load", func,arrForFunc,()=>pC.Name, ()=>pC.ID, ()=>pC.SaveDate);
               fileList.Add(fileForLoad);
            }
            Button exit = new("exit_button",null,nullArr);
            fileList.Add(exit);

            TextLabel[] fileArray = fileList.ToArray();

            UiList<TextLabel> uiListForLoad = new(1,fileArray);

            uiListForLoad.Move(out IButton button);
            button.OnClick(out object pl);
            if (pl != null)
            {
                return (Player)pl;
            }
            return player;
        }else
        {
            TextLabel lmao = new("save_not_found");
            Button lmaoButt = new("exit_button",null,nullArr);

            UiList<TextLabel> NoSaves = new(1,lmao, lmaoButt);
            NoSaves.Move(out IButton button);
            return null;
        }
        }
    }





