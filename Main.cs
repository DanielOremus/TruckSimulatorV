using TruckSimulatorV.utils;
using GTA;
using System;
using System.Windows.Forms;
using TruckSimulatorV.config;
using TruckSimulatorV.ui;

namespace TruckSimulatorV
{
    public class Main : Script
    {
        private Config MainConfig;
        private KeysSection.ScriptKeys ScriptKeys;
        private JobMap JobMap;
        private JobMenu JobMenu;
        public Main()
        {
            Tick += OnTick;
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            Aborted += OnAbort;

            Interval = 10;

            Init();
        }
        void OnTick(object sender, EventArgs e)
        {
            JobMap.RenderMarker();

            UIManager.Pool.Process();

            if (JobMap.IsOnMarker(Game.Player.Character.Position) && !JobMenu.Menu.Visible)
                JobMenu.ShowOpenHint(ScriptKeys.ToggleMenuKey);
        }
        void OnKeyDown(object sender, KeyEventArgs e)
        {

        }
        void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == ScriptKeys.ToggleMenuKey && JobMap.IsOnMarker(Game.Player.Character.Position))
            {
                JobMenu.Open();
            }
        }

        void OnAbort(object sender, EventArgs e)
        {
            JobMap.RemoveBlips();
        }

        public void InitScriptSettings()
        {
            MainConfig = new Config(Constants.CONFIG_FILE_PATH);
            var keySection = MainConfig.RegisterSection<KeysSection>(Constants.SettingsSectionName.KEY_SECTION);
            MainConfig.InitAllSections();
            ScriptKeys = keySection.GetKeys();
        }

        public void InitScriptMenu()
        {
            JobMenu = JobMenu.Instance;
            UIManager.RegisterMenu(JobMenu.Menu);

        }

        public void InitMapObjects()
        {
            JobMap = new JobMap();
            JobMap.CreateBlip();
            Logger.SendLog("Map preparation finished successfully");
        }

        public void Init()
        {
            Logger.Clear();

            InitScriptSettings();

            InitMapObjects();

            InitScriptMenu();

            Logger.SendLog($"Initialized {Constants.SCRIPT_NAME} script");

        }

    }
}
