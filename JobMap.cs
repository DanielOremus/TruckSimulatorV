using GTA;
using GTA.Math;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.config;

namespace TruckSimulatorV
{
    public class JobMap
    {
        public Vector3 MarkerCoordinates { get; private set; }
        public Vector3 Direction { get; private set; }
        public MarkerType Type { get; private set; }
        public Color Color { get; private set; }
        public Vector3 Rotation { get; private set; }
        public Vector3 MarkerScale { get; private set; }

        public Vector2 BlipCoordinates { get; private set; }
        public BlipSprite BlipSprite { get; private set; }
        public string BlipName { get; private set;}
        public float BlipScale { get; private set; }

        private readonly List<Blip> blips = new List<Blip>();

        public JobMap(Vector3 markerCoordinates, Vector3 direction, MarkerType type, Color color, Vector3 rotation, Vector3 markerScale, Vector2 blipCoordinates, BlipSprite blipSprite, string blipName, float blipScale)
        {
            MarkerCoordinates = markerCoordinates;
            Direction = direction;
            Type = type;
            Color = color;
            Rotation = rotation;
            MarkerScale = markerScale;
            BlipCoordinates = blipCoordinates;
            BlipSprite = blipSprite;
            BlipName = blipName;
            BlipScale = blipScale;
        }

        public JobMap()
        {
            MarkerCoordinates = Constants.Marker.COORDS;
            Direction = Constants.Marker.DIRECTION;
            Type = Constants.Marker.TYPE;
            Color = Constants.Marker.COLOR;
            Rotation = Constants.Marker.ROTATION;
            MarkerScale = Constants.Marker.SCALE;
            BlipCoordinates = Constants.Blip.COORDS;
            BlipSprite = Constants.Blip.SPRITE;
            BlipName = Constants.Blip.NAME;
            BlipScale = Constants.Blip.SCALE;
        }

        public void RenderMarker() {
            World.DrawMarker(Type,MarkerCoordinates,Direction,Rotation,MarkerScale,Color);
        }
        public void CreateBlip()
        {
            Blip blip = Blip.Create(BlipCoordinates);
            blip.Sprite = BlipSprite;
            blip.Name = BlipName;
            blip.Scale = BlipScale;
            blip.IsShortRange = true;
            blips.Add(blip);
        }

        public void RemoveBlips()
        {
            foreach (Blip blip in blips)
            {
                blip.Delete();
            }
        }

        public bool IsOnMarker(Vector3 characterPos)
        {
            var distance = Vector3.Distance(characterPos, MarkerCoordinates);
            return distance <= 1.3f;
        }
    }
}
