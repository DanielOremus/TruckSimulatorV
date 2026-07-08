using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LemonUI.Menus;
using TruckSimulatorV.config;

namespace TruckSimulatorV.ui
{
    public class JobMenu
    {
        private static JobMenu instance;
        public static JobMenu Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new JobMenu();
                }
                return instance;
            }
            
        }

        public NativeMenu Menu
        {
            get; private set;
        }

        private JobMenu()
        {
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menu = new NativeMenu(Constants.SCRIPT_NAME, "Main");
            //populate with items
            var startJob = new NativeItem("Start Job!");
          
            menu.Add(startJob);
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

        public void ShowOpenHint(Keys key) {
            GTA.UI.Screen.ShowHelpTextThisFrame($"Press ~y~{key}~w~ to open {Constants.SCRIPT_NAME} Menu");
        }
    }
}
