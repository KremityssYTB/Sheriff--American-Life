using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Authored parking slot metadata for a residential property; it does not spawn or park a vehicle.</summary>
    public sealed class ResidentialGarageSlot : MonoBehaviour
    {
        [SerializeField] private string garageId = "OCALA_STARTER_HOME";
        [SerializeField] private string slotId = "HOME_DRIVEWAY_SLOT_01";
        [SerializeField] private float interactionRadius = 15f;

        public string GarageId => garageId;
        public string SlotId => slotId;

        public void Configure(string nextGarageId, string nextSlotId, float radius)
        {
            if (!string.IsNullOrWhiteSpace(nextGarageId)) garageId = nextGarageId;
            if (!string.IsNullOrWhiteSpace(nextSlotId)) slotId = nextSlotId;
            interactionRadius = Mathf.Clamp(radius, 2f, 30f);
        }

        public bool IsInRange(Vector3 position)
        {
            Vector3 delta = position - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= interactionRadius * interactionRadius;
        }
    }
}