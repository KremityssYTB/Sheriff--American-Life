using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Local interaction marker for the prototype vehicle service point.</summary>
    public sealed class VehicleServicePoint : MonoBehaviour
    {
        [SerializeField] private string serviceId = "OCALA_AUTO_SERVICE";
        [SerializeField] private string displayName = "Ocala Auto Service";
        [SerializeField] private float interactionRadius = 17f;

        public string ServiceId => serviceId;
        public string DisplayName => displayName;

        public void Configure(string id, string name, float radius)
        {
            if (!string.IsNullOrWhiteSpace(id)) serviceId = id.Trim();
            if (!string.IsNullOrWhiteSpace(name)) displayName = name.Trim();
            interactionRadius = Mathf.Clamp(radius, 2f, 50f);
        }

        public bool IsInRange(Vector3 position)
        {
            Vector3 offset = position - transform.position;
            offset.y = 0f;
            float radius = Mathf.Clamp(interactionRadius, 2f, 50f);
            return offset.sqrMagnitude <= radius * radius;
        }
    }
}
