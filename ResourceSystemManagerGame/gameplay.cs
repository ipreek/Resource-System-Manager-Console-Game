using System;
using System.Threading;
using System.Threading.Tasks.Dataflow;

namespace RSM;

public static class Gameplay
{
    public static bool ProgramIsRunning = false;
    public static Thread producingThread = new Thread(new ParameterizedThreadStart(threads.ProducingThread));
    public static string version;
    static Gameplay(){
        producingThread.Name = "ProducingThread";
    }

    public static bool GetId(out string? playerId)
    {
        playerId = "";
        
        List<playerCopy> listOfPlayers = SaveAndLoad.LoadAllFiles();
        List<string> ListOfIds = new List<string>();
        foreach(playerCopy pC in listOfPlayers)
        {
            ListOfIds.Add(pC.ID);
        }

        ListOfIds.Sort();
        string? lastPlayer = null;

        if(ListOfIds.Count != 0){
        try{
        lastPlayer = ListOfIds[^1];
        }catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }}

        if (lastPlayer == null)
        {
            return false;
        }
        else
        {
            playerId = lastPlayer;
            return true;
        }
    }

    public static void Start()
    {
        #if !DEBUG
        Console.Clear();
        #endif
        while(ProgramIsRunning == true){
        
        Player? player = null;
        while(player == null && ProgramIsRunning == true){
            player = GameMethods.Menu();
        }
        if(player != null){
        threads.ThreadIsRunning = true;
        try{
            producingThread = new Thread(new ParameterizedThreadStart(threads.ProducingThread));
            producingThread.Start(player);
            Update(player);
        }catch(Exception ex)
            {
                Console.WriteLine("{0}\n{1}",ex.Message, ex.StackTrace);
                Console.WriteLine("Thread terminated!");
                Console.ReadLine();
            }
        }}
    }

    public static void Update(Player? player)
    {
        #if !DEBUG
        Console.Clear();
        #endif
        while(ProgramIsRunning==true){
        Action<object> bAct = GameMethods.Build;
        Action wAct = player.Work;
        Action<object> iAct = GameMethods.Info;
        Action<object> sAct = GameMethods.Sell;
        Action<object> svAct = SaveAndLoad.Save;
        Action eAct = ToMenu;

        Button bButt = new("build", bAct);
        Button wButt = new("work", wAct);
        Button iButt = new("info", iAct);
        Button sButt = new("sell", sAct);
        Button svButt = new("save", svAct);
        Button exit = new("exit_button", eAct);

        UiList<TextLabel> ui = new(false,3,bButt, wButt, iButt, sButt, svButt, exit);
        ui.Move(out Button button);
            if (button.anonymAction != null)
            {
                button.OnClick();
               
            }
            if (button.PlayerAction != null)
            {
                button.OnClick(player);
            }
            
            }
    }

    public static void ToMenu()
    {
        #if !DEBUG
                Console.Clear();
                #endif
                producingThread.Interrupt();
                threads.ThreadIsRunning = false;
                producingThread.Join();
                Start();
    }

    public static void Exit()
    {
        ProgramIsRunning = false;
        producingThread.Interrupt();
        threads.ThreadIsRunning = false;
        try{
        producingThread.Join();
        }catch(Exception ex)
        {
            Console.WriteLine("Thread not started!");
        }
    }
}
