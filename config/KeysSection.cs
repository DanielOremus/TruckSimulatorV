using TruckSimulatorV.utils;
using GTA;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TruckSimulatorV.config
{
    public class KeysSection : BaseSection
    {
        public class ScriptKeys
        {
            private static ScriptKeys _instance;
            public static ScriptKeys GetInstance()
            {
                if (_instance == null)
                {
                    _instance = new ScriptKeys();
                }
                return _instance;
            }
               
            public Keys ToggleMenuKey { get; private set; } = Keys.F10;
            public Keys ShowPosKey { get; private set; } = Keys.F5;
        }
        public ScriptKeys GetKeys()
        {
            return ScriptKeys.GetInstance();
        }

        public KeysSection(string name) : base(name) { }

        public override void InitSection(ScriptSettings scriptSettings)
        {
            var keyProps = typeof(ScriptKeys).GetProperties().Where(prop => prop.Name.EndsWith("Key"));
            foreach (var prop in keyProps)
            {
                bool found = scriptSettings.TryGetValue<Keys>(SectionName, prop.Name, out Keys key);

                if (found)
                {
                    prop.SetValue(ScriptKeys.GetInstance(), key);
                }
                else
                {
                    var defaultValue = prop.GetValue(ScriptKeys.GetInstance());
                    scriptSettings.SetValue(SectionName, prop.Name, defaultValue);
                    Logger.SendLog($"Unsupported key value in \"{prop.Name}\". Applying default: {defaultValue}", Logger.LogType.WARN);
                }
            }
            Logger.SendLog($"Successfully loaded \"{SectionName}\" section");
        }
    }
}
