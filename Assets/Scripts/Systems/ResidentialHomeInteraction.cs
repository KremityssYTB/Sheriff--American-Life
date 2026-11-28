using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Local residential door interaction that moves the deputy between the exterior and one greybox interior.</summary>
    public sealed class ResidentialHomeInteraction : MonoBehaviour
    {
        [SerializeField] private string propertyId = "OCALA_STARTER_HOME";
        [SerializeField] private string displayName = "Ocala Starter Home";
        [SerializeField] private float interactionRadius = 12f;
        [SerializeField] private Vector3 exteriorReturnPoint = new Vector3(-170f, 0f, 88f);
        [SerializeField] private Vector3 interiorSpawnPoint = new Vector3(340f, 0f, 340f);
        private bool isInside;

        public string PropertyId => propertyId;
        public string DisplayName => displayName;
        public bool IsInside => isInside;
        public bool IsInRange(Vector3 playerPosition)
        {
            Vector3 delta = playerPosition - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= interactionRadius * interactionRadius;
        }

        public bool TryToggle(Vector3 playerPosition, out Vector3 destination)
        {
            destination = playerPosition;
            if (isInside)
            {
                isInside = false;
                destination = exteriorReturnPoint;
                return true;
            }
            if (!IsInRange(playerPosition)) return false;
            isInside = true;
            destination = interiorSpawnPoint;
            return true;
        }
    }
}