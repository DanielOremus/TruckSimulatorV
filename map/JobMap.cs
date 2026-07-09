using GTA;
using GTA.Math;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.config;
using TruckSimulatorV.constants;
using TruckSimulatorV.map.interfaces;
using TruckSimulatorV.utils;

namespace TruckSimulatorV
{
    public class JobMap
    {
        private static JobMap _instance;
        private readonly Dictionary<ScriptBlips.BlipId, Blip> blips = new Dictionary<ScriptBlips.BlipId, Blip>();
        private JobMap()
        {
            
        }

        public static JobMap GetInstance()
        {
            if (_instance == null)
            {
                _instance = new JobMap();
            }
            return _instance;
        }

        public void RenderJobMarker(){
            //T marker = (T)typeof(T).GetField("Instance").GetValue(null);

            World.DrawMarker(ScriptMarkers.JobMarker.Type, ScriptMarkers.JobMarker.Coords,
                ScriptMarkers.JobMarker.Direction, ScriptMarkers.JobMarker.Rotation,
                ScriptMarkers.JobMarker.Scale, ScriptMarkers.JobMarker.Color);
        }
        public void RenderMarker<T>(T marker) where T : IScriptMarker
        {
                World.DrawMarker(marker.Type, marker.Coords,
                marker.Direction, marker.Rotation,
                marker.Scale, marker.Color);
        }
        public Blip CreateBlip<T>(T blip) where T : IStaticBlip
        {
            var mapBlip = Blip.Create(blip.Coords);
            mapBlip.Sprite = blip.Sprite;
            mapBlip.Color = blip.Color;
            mapBlip.Name = blip.Name;
            mapBlip.Scale = blip.Scale;
            mapBlip.IsShortRange = blip.IsShortRange;
            blips[blip.Id] = mapBlip;
            return mapBlip;
        }
        public Blip CreateBlip<T, E>(T blip, E entity) where T: IScriptBlip where E: Entity
        {

            var entityBlip = entity.AddBlip();
            entityBlip.Sprite = blip.Sprite;
            entityBlip.Color = blip.Color;
            entityBlip.Name = blip.Name;
            entityBlip.Scale = blip.Scale;
            entityBlip.IsShortRange = blip.IsShortRange;

            blips[blip.Id] = entityBlip;
            return entityBlip;
        }

        public void RemoveAllBlips()
        {
            foreach (var pair in blips)
            {
                pair.Value.Delete();
            }
        }

        public bool IsOnJobMarker(Vector3 characterPos, float maxDistance)
        {
            var distance = Vector3.Distance(characterPos, ScriptMarkers.JobMarker.Coords);
            return distance <= maxDistance;
        }
        public bool IsOnMarker<T>(T marker, Vector3 characterPos, float maxDistance) where T: struct
        {
            if(marker is ScriptMarker markerData)
            {
                var distance = Vector3.Distance(characterPos, markerData.Coords);
                return distance <= maxDistance;
            }
            return false;
        }
    }
}
