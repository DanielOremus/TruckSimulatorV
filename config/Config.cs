using TruckSimulatorV.config;
using TruckSimulatorV.utils;
using GTA;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckSimulatorV.config
{
    public class Config
    {
        public readonly ScriptSettings scriptSettings;
        private readonly string _settingsFileName;
        private readonly List<BaseSection> _sections = new List<BaseSection>();
        public Config(string pathToSettingsFile)
        {
            var (fileName, settings) = ReadSettingsFile(pathToSettingsFile);
            scriptSettings = settings;
            _settingsFileName = fileName;
        }
        public void Save()
        {
            scriptSettings.Save();
        }
        private Tuple<string, ScriptSettings> ReadSettingsFile(string path)
        {
            ScriptSettings settings;
            string fileName = path.Split('\\').Last();
            if (!File.Exists(path))
            {
                Logger.SendLog($"Config file \"{fileName}\" not found. Creating with default settings");
                File.Create(path).Dispose();
            }
            settings = ScriptSettings.Load(path);
            
            return new Tuple<string, ScriptSettings>(fileName,settings);
        }
        public void InitAllSections()
        {
            foreach (BaseSection section in _sections)
            {
                section.InitSection(scriptSettings);
            }
            Save();
            Logger.SendLog($"Successfully applied settings from \"{_settingsFileName}\" file");
        }

        public T RegisterSection<T>(string sectionName) where T : BaseSection
        {
            var section = (T)Activator.CreateInstance(typeof(T), sectionName);
            _sections.Add(section);
            return section;

        }
    }
}
