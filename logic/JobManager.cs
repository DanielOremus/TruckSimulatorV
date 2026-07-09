using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.constants;
using TruckSimulatorV.map.interfaces;

namespace TruckSimulatorV.logic
{
    public class JobManager
    {
        public enum JobPhase
        {
            None,
            Setup,
            WaitUntilInTruck,
            DrivingToTrailer,
            TruckDestroyed,
            DrivingToDropoff,
            Delivered
        }
        private static JobManager _instance;
        private Vehicle _truck;
        private Vehicle _trailer;
        private readonly JobMap _jobMap = JobMap.GetInstance();
        public JobPhase CurrentPhase { get; private set; } = JobPhase.None;
        private JobManager() { }
        public static JobManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new JobManager();
            }
            return _instance;
        }
        public void StartJob() {
            CurrentPhase = JobPhase.Setup;
        }
        public void RemoveVehicles()
        {
            _truck.Delete();
            _truck = null;
            _trailer.Delete();
            _trailer = null;

        }

        public void OnTick()
        {
            if(CurrentPhase != JobPhase.None)
            {
                switch (CurrentPhase)
                {
                    case JobPhase.Setup:
                        Setup();
                        break;
                    case JobPhase.WaitUntilInTruck:
                        WaitUntilInTruck();
                        break;
                    case JobPhase.DrivingToTrailer:
                        DrivingToTrailer();
                        break;

                }
            }
        }
        private void Setup()
        {
            //Spawn truck and trailer
            _truck = Vehicle.Create(VehicleHash.Phantom, new Vector3(168.8574f, 2761.051f, 43.42461f), 187f);
            _trailer = Vehicle.Create(VehicleHash.Trailers3, new Vector3());
            CurrentPhase = JobPhase.WaitUntilInTruck;

        }
        private void WaitUntilInTruck() {
            if (Game.Player.Character.IsInVehicle(_truck))
            {
                _truck?.AttachedBlip?.Delete();
                if(_trailer.AttachedBlips.Length == 0)
                {
                    var blip = _jobMap.CreateBlip(ScriptBlips.TrailerBlip, _trailer);
                    blip.ShowRoute = true;
                }
                CurrentPhase = JobPhase.DrivingToTrailer;
            }
            else
            {
                GTA.UI.Screen.ShowSubtitle($"Enter ~b~{_truck.LocalizedName}~w~", -1);
                if(_truck.AttachedBlips.Length == 0)
                {
                    var blip = _jobMap.CreateBlip(ScriptBlips.TruckBlip, _truck);
                    blip.IsFriendly = true;
                }
            }
        }
        private void DrivingToTrailer()
        {
            if (!Game.Player.Character.IsInVehicle(_truck))
            {
                CurrentPhase = JobPhase.WaitUntilInTruck;
            }
            //Check if on blip
        }
    }
}
