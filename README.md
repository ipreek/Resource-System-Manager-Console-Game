**Resource-System-Manager-Console-Game**

Simple game about managing resources and buying factories, that helps you to do the work.

Select action from displayed actions via arrows => press `<Enter>`.
* Work for money.
* Buy buildings to produce resources.
* Sell resources to make more money.
* Be careful! If you don't manage your plan carefully you can fall into bankruptcy.
* You can sell unprofitable buildings to emerge from bankruptcy.

Path to game files:

* Windows: `C:\Users\[username]\AppData\Local\RSM`
* Linux: `/home/[username]/.local/share/RSM`
* macOS: `/Users/[username]/Library/Application Support/RSM`

If you added something in game via `config.json` or `[yourLang].json` and want to undo your changes just delete that files and run game another time.

How create mods for game:

* Download .exe file of game
* Add reference to you project
* type `using RSM;`
* Now create main type of your mode:
    `public static class ModeType: IMod
    {
        public Name {get;set;} //name of your mode
        public Version {get;set;} //version of game you create your mode for
        public void OnStart(); //here you write code that happened on start of the game
        public void PerTick(); //here you write code that happened every 50-100 ms
    }`
* In your code you may reference to In-Game types and methods (maybe i will create a wiki but not today)
* Build your project as .dll and copy it to your mod folder
* Later move your folder to `RSM/Mods`

* You may create .json files for your mode and move it to mod folder
* You may change in-game files via .json in your mod file. Create file with these name:
    `eng.json rus.json config.json resources.json`
* Then add a json string to it
* !!!EVERY JSON FILES DESERIALIZE IN `DIictionary<object,object>` EXCEPT RESOIRCES.JSON IT DESERIALIZE IN `List<ResourceConfig>`

by ipreek