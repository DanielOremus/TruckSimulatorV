using TruckSimulatorV.utils;
using GTA;
using System;
using System.Windows.Forms;
using TruckSimulatorV.config;
using TruckSimulatorV.ui;
using GTA.Math;
using TruckSimulatorV.constants;
using TruckSimulatorV.logic;

namespace TruckSimulatorV
{
    public class Main : Script
    {
        private Config MainConfig;
        private KeysSection.ScriptKeys ScriptKeys;
        private readonly JobMap JobMap = JobMap.GetInstance();
        private readonly JobMenu JobMenu = JobMenu.GetInstance();
        private readonly JobManager JobManager = JobManager.GetInstance();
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
            JobMap.RenderMarker(ScriptMarkers.JobMarker);

            UIManager.Pool.Process();

            if (JobMap.IsOnMarker(ScriptMarkers.JobMarker, Game.Player.Character.Position, 1.3f) && !JobMenu.Menu.Visible)
                JobMenu.ShowOpenHint(ScriptKeys.ToggleMenuKey);

            JobManager.OnTick();
        }
        void OnKeyDown(object sender, KeyEventArgs e)
        {

        }
        void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == ScriptKeys.ToggleMenuKey && JobMap.IsOnMarker(ScriptMarkers.JobMarker, Game.Player.Character.Position, 1.3f))
            {
                JobMenu.Open();
            }
            if(e.KeyCode == ScriptKeys.ShowPosKey)
            {
                Vector3 pos = Game.Player.Character.Position;
                float heading = Game.Player.Character.Heading;
                GTA.UI.Notification.PostTicker($"X: {pos.X}, Y: {pos.Y}, Z: {pos.Z}, H: {heading}", true);
                //
                System.IO.File.WriteAllText(@"scripts/TruckSimulatorV_coords.ini", $"OUTPUT:\n{pos.X}, {pos.Y}, {pos.Z}, {heading}");
            }
        }

        void OnAbort(object sender, EventArgs e)
        {
            JobMap.RemoveAllBlips();
            JobManager.RemoveVehicles();
        }

        public void InitScriptSettings()
        {
            MainConfig = new Config(Constants.CONFIG_FILE_PATH);
            var keySection = MainConfig.RegisterSection<KeysSection>(ScriptSettingsSections.KeySection);
            MainConfig.InitAllSections();
            ScriptKeys = keySection.GetKeys();
        }

        public void InitScriptMenu()
        {
            UIManager.RegisterMenu(JobMenu.Menu);
        }

        public void InitMapObjects()
        {
            JobMap.CreateBlip(ScriptBlips.JobBlip);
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
