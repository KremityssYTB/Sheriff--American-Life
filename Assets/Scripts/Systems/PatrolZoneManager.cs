using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class PatrolZone
    {
        public string zoneId;
        public string displayName;
        public string description;
        public bool isPlayable;
    }

    /// <summary>Authored patrol beat metadata. Only Ocala Central is playable in the current greybox.</summary>
    public sealed class PatrolZoneManager : MonoBehaviour
    {
        [SerializeField] private List<PatrolZone> zones = new List<PatrolZone>
        {
            new PatrolZone
            {
                zoneId = "OCALA_CENTRAL",
                displayName = "Ocala Central",
                description = "Initial playable patrol beat in the Ocala greybox district.",
                isPlayable = true
            },
            new PatrolZone
            {
                zoneId = "OCALA_NORTH",
                displayName = "Ocala North",
                description = "Planned expansion beat; roads and boundaries are not implemented.",
                isPlayable = false
            },
            new PatrolZone
            {
                zoneId = "OCALA_SOUTH",
                displayName = "Ocala South",
                description = "Planned expansion beat; roads and boundaries are not implemented.",
                isPlayable = false
            },
            new PatrolZone
            {
                zoneId = "BELLEVIEW",
                displayName = "Belleview",
                description = "Planned expansion beat; no playable district is implemented.",
                isPlayable = false
            }
        };

        public string DefaultZoneId => "OCALA_CENTRAL";
        public IReadOnlyList<PatrolZone> Zones => zones;
        public event Action<PatrolZone> ZoneSelected;

        public PatrolZone GetZone(string zoneId)
        {
            return zones.Find(item => item != null &&
                string.Equals(item.zoneId, zoneId, StringComparison.Ordinal));
        }

        public List<PatrolZone> GetPlayableZones()
        {
            return zones.FindAll(item => item != null && item.isPlayable);
        }

        public bool SelectZone(string zoneId)
        {
            PatrolZone zone = GetZone(zoneId);
            if (zone == null || !zone.isPlayable) return false;
            ZoneSelected?.Invoke(zone);
            return true;
        }
    }
}