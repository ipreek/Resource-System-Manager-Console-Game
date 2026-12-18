using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace RSM;


public interface IRenderable
{
    public void Render();
    public string Text {get;set;}
    public string RenderedText {get;set;}
    public bool IsChangedable {get;set;}
}
public interface IButton : IRenderable
{
    public void OnClick(out object obj);
    public void Choose();
    public void UnChoose();
    public bool IsChoosed {get;set;}
}
public class TextLabel : IRenderable 
{
    public string Text {get;set;}
    public string RenderedText{get;set;}
    public bool IsChangedable {get;set;} = false;
    public List<Func<object>> paramList {get;set;} = new();
    object _lock = new();

    public void Render()    
    {
        string res = RenderedText;
      
        if(paramList.Count > 0)
        {
        StringBuilder sb = new StringBuilder();
        
        lock(_lock){
        var values = paramList.Select(f=>f()).ToArray();
        

        sb.AppendFormat(RenderedText, values);
        
            res = sb.ToString();
        }
            Console.Write(res);
            return;
        }
        Console.Write(res);
    }


    public TextLabel(string locDict, params Func<object>[] parametrs)
    {
        string getloc = Loc.Dict[locDict];
        this.Text = getloc;
        RenderedText = Text;
        foreach(Func<object> obj in parametrs)
        {
            paramList.Add((Func<object>)obj);
        }
    }
    public TextLabel(string locDict, bool IsChange, params Func<object>[] parametrs)
    {
        IsChangedable = IsChange;
        string getloc = Loc.Dict[locDict];
        this.Text = getloc;
        RenderedText = Text;
        foreach(Func<object> obj in parametrs)
        {
            paramList.Add((Func<object>)obj);
        }
    }
}

public class Button :TextLabel, IRenderable, IButton
{
    public int numberInUi {get;set;}
    public Button(string text, object delegat ,object[] info,params Func<object>[] listParams) : base(text, true,listParams)
    {
        if (delegat is Action)
        {
            anonymAction = (Action)delegat;
        }else if (delegat is Action<object>)
        {
            PlayerAction = (Action<object>)delegat;
        }else if (delegat is Action<object, object>)
        {
            doubleAct = (Action<object,object>)delegat;
        }else if (delegat is Action<object, object, object>)
        {
            tripleAct = (Action<object,object,object>)delegat;
        }else if (delegat is Func<object>)
        {
            objectFunc = (Func<object>)delegat;
        }else if (delegat is Func<object, object>)
        {
            doubleFunc = (Func<object,object>)delegat;
        }else if (delegat is Func<object, object, object>)
        {
            tripleFunc = (Func<object,object,object>)delegat;
        }else if (delegat is Func<object, object, object, object>)
        {
            quadripleFunc = (Func<object, object,object,object>)delegat;
        }

        List<object> infoList = info.ToList<object>();
            if(infoList.Count>0){
                this.info1 = infoList[0];
                if(infoList.Count>1){
                    this.info2 = infoList[1];
                    if(infoList.Count>2){
                        this.info3 = infoList[2];
                    }
                }
            }
    }

    public void OnClick(out object obj)
    {
        obj = null;
        if(this.IsChoosed){
        if (anonymAction != PlaceHolderAction)
        {
            anonymAction();
            this.UnChoose();
            return;
        }else if (PlayerAction != PlaceHolderAction)
        {
            PlayerAction(info1);
            this.UnChoose();
            return;
        }else if(doubleAct != PlaceHolderAction)
        {
            doubleAct(info1, info2);
            this.UnChoose();
            return;
        }else if(tripleAct != PlaceHolderAction)
        {
            tripleAct(info1, info2, info3);
            this.UnChoose();
            return;
        }else if (objectFunc != PlaceHolderFunc)
        {
            obj = objectFunc();
            this.UnChoose();
            return;
        }else if (doubleFunc != PlaceHolderFunc)
        {
            obj = doubleFunc(info1);
            this.UnChoose();
            return;
        }else if (tripleFunc != PlaceHolderFunc)
        {
            obj = tripleFunc(info1, info2);
            this.UnChoose();
            return;
        }else if(quadripleFunc != PlaceHolderFunc)
        {
            obj = quadripleFunc(info1, info2, info3);
            this.UnChoose();
            return;
        }}
    }

    public object info1 {get;set;}
    public object info2 {get;set;}
    public object info3 {get;set;}
    public static void PlaceHolderAction()
    {}
    public static void PlaceHolderAction(object info1)
    {}
    public static void PlaceHolderAction(object info1, object info2)
    {}
    public static void PlaceHolderAction(object info1, object info2, object info3)
    {}
    

    public static object PlaceHolderFunc(){return null;}
    public static object PlaceHolderFunc(object info1){return null;}
    public static object PlaceHolderFunc(object info1, object info2){return null;}
    public static object PlaceHolderFunc(object info1, object info2, object info3){return null;}
    public Action anonymAction {get;set;} = PlaceHolderAction;
    public Action<object> PlayerAction {get;set;} = PlaceHolderAction;
    public Action<object, object> doubleAct {get;set;} = PlaceHolderAction;
    public Action<object, object, object> tripleAct {get;set;} = PlaceHolderAction;
    public Func<object> objectFunc {get;set;} = PlaceHolderFunc;
    public Func<object, object> doubleFunc {get;set;} = PlaceHolderFunc;
    public Func<object, object, object> tripleFunc {get;set;} = PlaceHolderFunc;
    public Func<object, object, object, object> quadripleFunc {get;set;} = PlaceHolderFunc;
    
    public List<object> delegatList {get;set;} = new();
    public bool IsChoosed{get;set;} = false;

    public void Choose()
    {
        this.IsChoosed = true;
        this.RenderedText = String.Format(">{0}  ", this.Text);
    }
    public void UnChoose()
    {
        this.IsChoosed = false;
        string newText = String.Format("{0}.{1}  ", numberInUi, Text);
        this.RenderedText = newText;
    }


    
}

public class UiList<T>
{
    public T UiElement {get;set;}
    private List<List<IRenderable>> Dimensions {get;set;} = new List<List<IRenderable>>();
    public UiList(int LengthOfUiDimension ,params IRenderable[] uiElements)
    {
        int index = 0;
        int dims = 0;

        float dimAmmountF = 1F;
        int dimAmmount = 1;
        List<IRenderable> listOfButtonsOnly = new();

        foreach(IRenderable tl in uiElements)
        {
            if(tl is IButton)
            {
                listOfButtonsOnly.Add(tl);
            }
        }
        float paramLength = listOfButtonsOnly.Count();

        dimAmmountF += paramLength/LengthOfUiDimension;

        int x = (int)dimAmmountF;
        float frac = dimAmmountF-x;

        if (frac > 0)
        {
            dimAmmountF++;
        }

        dimAmmount = (int)dimAmmountF;
        

        for (int i = 0; i<dimAmmount; i++){
            List<IRenderable> localList = new List<IRenderable>();
            this.Dimensions.Add(localList);
        }

        foreach(IRenderable element in uiElements)
        {
            if (element is not IButton)
            {
                this.Dimensions[0].Add(element);
            }else{
            if (index % LengthOfUiDimension != 0)
            {
                this.Dimensions[dims].Add(element);
                index++;
                
            }
            else
            {
                dims++;
                this.Dimensions[dims].Add(element);
                index++;
            }

            }
        }
            int currentLeng = Dimensions[0].Count;
            for(int i =0; i< currentLeng; i++)
            {
                if(Dimensions[0][i] is InputField inputField)
                {
                    Dimensions[0].RemoveAt(i);
                    Dimensions[0].Add(inputField);
                    break;
                }
            }
    }

    public IRenderable GetElement(int dim, int element) => this.Dimensions[dim][element];

    public int GetIndex(int dim, TextLabel element) => this.Dimensions[dim].FindIndex(e => e.Equals(element));

    public int GetDimension(IRenderable element)
    {   int defaultDim = -1;
        foreach(List<IRenderable> localList in this.Dimensions)
        {
            if(localList.Contains(element))
                return this.Dimensions.FindIndex(l => l.Equals(localList));
        }
        return defaultDim;
    }

    public int GetIndex(IRenderable element)
    {
        int dim = GetDimension(element);
        return this.Dimensions[dim].FindIndex(e => e.Equals(element));
    }

    Dictionary<IRenderable, (int,int)> listOfButtCoord = new();

    public void RenderAll()
    {
        int sum =0;
        foreach(List<IRenderable> list in Dimensions)
        {
            Console.Write("\n");
            foreach(IRenderable tl in list)
            {   
                if (tl.IsChangedable)
                {
                    if(!listOfButtCoord.ContainsKey(tl)){
                    (int LeftCurrPos, int TopCurrPos)= Console.GetCursorPosition();
                    listOfButtCoord.Add(tl, (LeftCurrPos, TopCurrPos));
                    }
                }
                
                if(tl is IButton){
                sum++;
                string newText = $"{sum}.{tl.Text}  ";
                
                if ((tl as IButton).IsChoosed == false){
                tl.RenderedText = newText;}
                tl.Render();
                
                (tl as Button).numberInUi = sum;
                }
                else
                {
                    tl.Render();
                }

                
            }
        }
    }

    public void RenderAllChangedable()
    {

            foreach(var changedable in listOfButtCoord)
            {
                int top = changedable.Value.Item2;
                int left = changedable.Value.Item1;

                Console.SetCursorPosition(left, top);
                changedable.Key.Render();
            }
    }
    public void Move(out IButton? button)
    {
        
        Pointer MovingPointer = new Pointer();
        IButton? selectedButton = (IButton)Dimensions[1][0];
        IButton? lastButton = (IButton)Dimensions[1][0];
        button = null;
        bool breakTheCycle = false;

        try{
        MovingPointer.SelectButton(Dimensions, ref selectedButton, ref lastButton);
        }
        catch
        {
            button = null;
        }
        #if !DEBUG
            Console.Clear();
            #endif
        RenderAll();

        while(true){
            
            #if !DEBUG
            RenderAllChangedable();
            #endif

            #if DEBUG
            RenderAll();
            #endif

            if(Console.KeyAvailable){
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.DownArrow:
                    if(MovingPointer.Y != (Dimensions.Count-1) && (Dimensions[MovingPointer.Y].Count-1 >= MovingPointer.X)){
                        MovingPointer.Y++;
                    }
                break;
                case ConsoleKey.RightArrow:
                    if(MovingPointer.X == (Dimensions[MovingPointer.Y].Count-1) && MovingPointer.Y != (Dimensions.Count-1))
                    {
                        MovingPointer.X=0;
                        MovingPointer.Y++;
                    }else if(MovingPointer.X == (Dimensions[MovingPointer.Y].Count-1) && MovingPointer.Y == (Dimensions.Count-1))
                    {
                        MovingPointer.X=0;
                        MovingPointer.Y=1;
                    }
                    else
                    {
                        MovingPointer.X++;
                    }
                break;
                case ConsoleKey.LeftArrow:
                    if(MovingPointer.X==0 && MovingPointer.Y == 1)
                    {
                        MovingPointer.Y = Dimensions.Count-1;
                        MovingPointer.X = Dimensions[MovingPointer.Y].Count-1;
                    }else if(MovingPointer.X==0 && MovingPointer.Y != 1)
                    {
                        MovingPointer.Y--;
                        MovingPointer.X = Dimensions[MovingPointer.Y].Count-1;
                    }
                    else
                    {
                        MovingPointer.X--;
                    }
                break;
                case ConsoleKey.UpArrow:
                    if(MovingPointer.Y != 1)
                    {
                        MovingPointer.Y--;
                    }
                break;
                case ConsoleKey.Enter:
                    if(MovingPointer.SelectedButton != null)
                        {
                            button = MovingPointer.SelectedButton;
                            breakTheCycle = true;
                        }
                break; 
                #if DEBUG
                case ConsoleKey.M:
                        if (GameMethods.CurrentPlayer != null)
                        {
                            GameMethods.CurrentPlayer.AddMoney(50000000);
                        }
                break;
                #endif
            }
            lastButton?.UnChoose();
            
            MovingPointer.SelectButton(Dimensions, ref selectedButton, ref lastButton);
            selectedButton?.Choose();
            lastButton = (selectedButton != null) ? selectedButton : null;
            if(breakTheCycle == true)
            {
                break;
            }
            }
            Thread.Sleep(50);
        }
    }

}

public class Pointer
{
    public int Y {get;set;}
    public int X {get;set;}
    public IButton SelectedButton {get;set;}

    public Pointer()
    {
        this.Y=1;
        this.X=0;
    }

    public void SelectButton(IList<List<IRenderable>> list, ref IButton element, ref IButton lastB)
    {
        try{
        SelectedButton = (IButton)list[Y][X];
        SelectedButton.Choose();
        element = SelectedButton;
        }
        catch
        {
            SelectedButton = lastB;
            SelectedButton.Choose();
            element = SelectedButton;
        }
    }
}

public class InputField : TextLabel, IRenderable
{

    public object Input {get;set;}
    public InputField (string locDict, out object input) : base(locDict)
    {
        input = null;
        this.Input = null;
    }

    public void Render()
    {
        Console.WriteLine(RenderedText);
        this.Input = Console.ReadLine();
    }
}

public static class UserInterface
{
    public static List<IRenderable> MainMenu {get;set;} = new();
    public static List<IRenderable> GameMenu {get;set;} = new();
    public static List<IRenderable> MainMenuMod {get;set;} = new();
    public static List<IRenderable> GameMenuMod {get;set;} = new();
    private static object[] nullArr = {};
    public static void createMainMenu()
    {
        TextLabel name = new TextLabel("game_title", ()=>Gameplay.version);
        Func<Player> newGame = GameMethods.NewGame;
        Func<Player> loadGame = GameMethods.Load;
        Action changeLang = GameMethods.ChangeLang;
        Action logAc = GameMethods.UpdateLog;
        Action exit = Gameplay.Exit;
        
        Button newGameButt = new Button("start_menu", newGame, nullArr);
        Button loadGameButt = new Button("load_game", loadGame, nullArr);
        Button changeLangButt = new Button("change_lang", changeLang, nullArr);
        Button logB = new Button("log_button", logAc, nullArr);
        Button exitButt = new Button("exit_button", exit, nullArr);
        
        MainMenu.Clear();
        MainMenu.Add(name);
        MainMenu.Add(newGameButt);
        MainMenu.Add(loadGameButt);
        MainMenu.Add(changeLangButt);
        foreach(IRenderable tl in MainMenuMod)
        {
            MainMenu.Add(tl);
        }
        MainMenu.Add(logB);
        MainMenu.Add(exitButt);

    }

    public static void createGameMenu(Player player)
    {
        
        Action<object> bAct = GameMethods.Build;
        Action wAct = player.Work;
        Action<object> iAct = GameMethods.Info;
        Action<object> sAct = GameMethods.Sell;
        Action<object> svAct = SaveAndLoad.Save;
        Action eAct = Gameplay.ToMenu;

        object[] playerArr = {player};
        object[] nothingArr = {};

        Button bButt = new("build", bAct, playerArr);
        Button wButt = new("work", wAct, nothingArr);
        Button iButt = new("info", iAct, playerArr);
        Button sButt = new("sell", sAct, playerArr);
        Button svButt = new("save", svAct, playerArr);
        Button exit = new("exit_button", eAct, nothingArr);

        GameMenu.Clear();
        GameMenu.Add(bButt);
        GameMenu.Add(wButt);
        GameMenu.Add(iButt);
        GameMenu.Add(sButt);
        GameMenu.Add(svButt);
        foreach(IRenderable tl in GameMenuMod)
        {
            GameMenu.Add(tl);
        }
        GameMenu.Add(exit);
    }
}