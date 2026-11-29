using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Validates that an assigned personal-vehicle prefab is a drivable gameplay object,
    /// not a traffic-only visual mesh or placeholder record.
    /// </summary>
    public sealed class VehiclePrefabReadinessGate : MonoBehaviour
    {
        private GameObject candidatePrefab;

        public GameObject CandidatePrefab => candidatePrefab;

        public bool IsReady
        {
            get
            {
                return candidatePrefab != null &&
                    candidatePrefab.GetComponent<Rigidbody>() != null &&
                    candidatePrefab.GetComponent<PatrolVehicleController>() != null &&
                    candidatePrefab.GetComponent<Collider>() != null;
            }
        }

        public string Status
        {
            get
            {
                if (candidatePrefab == null) return "No drivable vehicle prefab assigned.";
                if (candidatePrefab.GetComponent<Rigidbody>() == null) return "Prefab needs a Rigidbody.";
                if (candidatePrefab.GetComponent<PatrolVehicleController>() == null)
                    return "Prefab needs PatrolVehicleController.";
                if (candidatePrefab.GetComponent<Collider>() == null) return "Prefab needs a root Collider.";
                return "Drivable prefab passes basic readiness checks.";
            }
        }

        public void Configure(GameObject prefab)
        {
            candidatePrefab = prefab;
        }
    }
}
