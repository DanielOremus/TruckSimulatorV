using GTA;

namespace TruckSimulatorV.config
{
    public abstract class BaseSection
    {
        public string SectionName { get; }
        protected BaseSection(string name)
        {
            SectionName = name;
        }
        public abstract void InitSection(ScriptSettings settingsFile);
    }
}
