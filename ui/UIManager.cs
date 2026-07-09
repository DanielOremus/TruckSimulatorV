using LemonUI;
using LemonUI.Menus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.config;
using TruckSimulatorV.utils;

namespace TruckSimulatorV.ui
{
    public class UIManager
    {
        private static readonly ObjectPool _pool = new ObjectPool();

        public static ObjectPool Pool => _pool;

        public static void RegisterMenu(NativeMenu menu)
        {
            Pool.Add(menu);
            Logger.SendLog($"Registered \"{menu.Name}\" menu");
        }

    }
}
