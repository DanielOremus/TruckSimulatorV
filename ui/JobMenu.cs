using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LemonUI.Menus;
using TruckSimulatorV.config;
using TruckSimulatorV.logic;

namespace TruckSimulatorV.ui
{
    public class JobMenu
    {
        private static JobMenu _instance;
        private readonly JobManager _jobManager;
        public NativeMenu Menu { get; private set; }
        private JobMenu(JobManager jobManager)
        {
            _jobManager = jobManager;
            BuildMenu();
        }
        public static JobMenu GetInstance()
        {
            if(_instance == null)
            {
                _instance = new JobMenu(JobManager.GetInstance());
            }
            return _instance;
        }
        private void BuildMenu()
        {
            var menu = new NativeMenu(Constants.SCRIPT_NAME, "Main");
            //populate with items
            var startItem = new NativeItem("Start Job!");
            startItem.Activated += OnJobStart;
            var endItem = new NativeItem("End job");
            endItem.Enabled = false;
            var contractItem = new NativeListItem<string>("Contract", "Higher contranct - more money", "Low", "Medium", "High");



            menu.Add(startItem);
            menu.Add(contractItem);
            menu.Add(endItem);
            Menu = menu;
        }
       
        public void Open()
        {
            Menu.Visible = true;
        }
        public void Close()
        {
            Menu.Visible = false;
        }
        private void OnJobStart(object sender, EventArgs e)
        {
            _jobManager.StartJob();
            Menu.Items.Last().Enabled = true;
            Close();
        }
        public void ShowOpenHint(Keys key) {
            GTA.UI.Screen.ShowHelpTextThisFrame($"Press ~y~{key}~w~ to open {Constants.SCRIPT_NAME} Menu");
        }
    }
}
