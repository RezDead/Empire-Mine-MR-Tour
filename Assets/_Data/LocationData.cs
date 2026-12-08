using System.Collections.Generic;
using UnityEngine;

namespace _Data
{
    [System.Serializable]
    public struct SLocationData
    {
        public string title;
        [TextArea(5, 15)]
        public string body;
        public Sprite qrCode;
    }

    [CreateAssetMenu(fileName = "LocationInfo", menuName = "Data/Location Info")]
    public class LocationData : ScriptableObject
    {
        public List<SLocationData> locations = new List<SLocationData>();
    }
}