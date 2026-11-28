using System;
using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Local interaction point for the first Ocala convenience store.</summary>
    public sealed class ConvenienceStoreInteraction : MonoBehaviour
    {
        [SerializeField] private string storeId = "OCALA_QUICK_STOP";
        [SerializeField] private string displayName = "Ocala Quick Stop";
        [SerializeField] private float interactionRadius = 18f;
        private bool isOpen;

        public string StoreId => storeId;
        public string DisplayName => displayName;
        public bool IsOpen => isOpen;
        public event Action<bool> OpenStateChanged;

        public void Configure(string id, string name, float radius = 18f)
        {
            if (!string.IsNullOrWhiteSpace(id)) storeId = id.Trim();
            if (!string.IsNullOrWhiteSpace(name)) displayName = name.Trim();
            interactionRadius = Mathf.Clamp(radius, 2f, 40f);
        }

        public bool IsInRange(Vector3 worldPosition)
        {
            Vector3 storePosition = transform.position;
            storePosition.y = 0f;
            worldPosition.y = 0f;
            return Vector3.Distance(storePosition, worldPosition) <= interactionRadius;
        }

        public bool ToggleOpen(Vector3 worldPosition)
        {
            if (!IsInRange(worldPosition)) return false;
            isOpen = !isOpen;
            OpenStateChanged?.Invoke(isOpen);
            return true;
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            OpenStateChanged?.Invoke(false);
        }
    }
}