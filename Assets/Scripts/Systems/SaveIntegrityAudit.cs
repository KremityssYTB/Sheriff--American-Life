using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class SaveIntegrityAuditResult
    {
        public string profileId;
        public int reportCount;
        public int witnessCount;
        public int dispatchCount;
        public int citationCount;
        public int bookingCount;
        public int shiftCount;
        public int backupRequestCount;
        public int radioEventCount;
        public int careerExperience;
        public int completedShifts;
        public int invalidPatrolZoneCount;
        public int storeBalance;
        public int storeTransactionCount;
        public int storeInventoryItemCount;
        public int invalidStoreDataCount;
        public int vehicleRecordCount;
        public int invalidVehicleOwnershipCount;
        public int duplicateIdCount;
        public int missingRecordIdCount;
        public int missingCaseReferenceCount;
        public bool profileIdValid;
        public bool profileStorageScoped;
        public bool passed;
        public List<string> issues = new List<string>();

        public string Summary =>
            (passed ? "AUDIT OK" : "AUDIT CHECK REQUIRED") +
            " | DUPLICATE IDS " + duplicateIdCount +
            " | MISSING IDS " + missingRecordIdCount +
            " | SHIFTS " + shiftCount + " | BACKUP " + backupRequestCount +
            " | RADIO " + radioEventCount + " | INVALID ZONES " + invalidPatrolZoneCount + " | STORE TX " + storeTransactionCount + " | VEHICLES " + vehicleRecordCount +
            " | MISSING CASE LINKS " + missingCaseReferenceCount;
    }

    /// <summary>Read-only integrity audit for the active fictional gameplay save profile.</summary>
    public static class SaveIntegrityAudit
    {
        public static SaveIntegrityAuditResult Run(
            IncidentReportBook reports,
            WitnessStatementBook witnesses,
            DispatchCallManager dispatch,
            TrafficCitationBook citations,
            ArrestBookingBook bookings,
            DeputyCareerBook career = null,
            PatrolShiftBook shifts = null,
            BackupRequestBook backups = null,
            RadioEventBook radio = null,
            PatrolZoneManager patrolZones = null,
            StoreEconomyBook storeEconomy = null,
            VehicleOwnershipBook vehicleOwnership = null)
        {
            var result = new SaveIntegrityAuditResult
            {
                profileId = SaveProfileContext.ActiveProfileId,
                profileIdValid = SaveProfileContext.IsSafeProfileId(SaveProfileContext.ActiveProfileId),
                profileStorageScoped = IsProfileStorageScoped()
            };

            if (!result.profileIdValid)
                result.issues.Add("Active profile identifier is invalid.");
            if (!result.profileStorageScoped)
                result.issues.Add("Active profile storage is outside the expected profile directory.");

            if (reports != null)
            {
                result.reportCount = reports.Reports.Count;
                CheckUniqueIds(result, reports.Reports, item => item != null ? item.incidentNumber : null, "report");
                foreach (IncidentReport item in reports.Reports)
                    if (item != null && string.IsNullOrWhiteSpace(item.caseId) &&
                        string.IsNullOrWhiteSpace(item.relatedIncidentId))
                        result.missingCaseReferenceCount++;
            }

            if (witnesses != null)
            {
                result.witnessCount = witnesses.Statements.Count;
                CheckUniqueIds(result, witnesses.Statements, item => item != null ? item.statementId : null, "witness");
                foreach (WitnessStatement item in witnesses.Statements)
                    if (item != null && string.IsNullOrWhiteSpace(item.caseId) &&
                        string.IsNullOrWhiteSpace(item.incidentId))
                        result.missingCaseReferenceCount++;
            }

            if (dispatch != null)
            {
                result.dispatchCount = dispatch.Calls.Count;
                CheckUniqueIds(result, dispatch.Calls, item => item != null ? item.callId : null, "dispatch");
                foreach (DispatchCall item in dispatch.Calls)
                    if (item != null && string.IsNullOrWhiteSpace(item.caseId) &&
                        string.IsNullOrWhiteSpace(item.sourceIncidentId))
                        result.missingCaseReferenceCount++;
            }

            if (citations != null)
            {
                result.citationCount = citations.Citations.Count;
                CheckUniqueIds(result, citations.Citations, item => item != null ? item.citationNumber : null, "citation");
                foreach (TrafficCitation item in citations.Citations)
                    if (item != null && string.IsNullOrWhiteSpace(item.caseId))
                        result.missingCaseReferenceCount++;
            }

            if (bookings != null)
            {
                result.bookingCount = bookings.Records.Count;
                CheckUniqueIds(result, bookings.Records, item => item != null ? item.bookingId : null, "booking");
                foreach (ArrestBookingRecord item in bookings.Records)
                    if (item != null && string.IsNullOrWhiteSpace(item.caseId))
                        result.missingCaseReferenceCount++;
            }

            if (career != null && career.Profile != null)
            {
                result.careerExperience = career.Profile.experiencePoints;
                result.completedShifts = career.Profile.completedShifts;
                if (career.Profile.completedShiftIds != null)
                    CheckUniqueIds(result, career.Profile.completedShiftIds, item => item, "career shift");
            }

            if (shifts != null)
            {
                var allShifts = new List<PatrolShiftRecord>(shifts.RecentShifts);
                if (shifts.ActiveShift != null) allShifts.Add(shifts.ActiveShift);
                result.shiftCount = allShifts.Count;
                CheckUniqueIds(result, allShifts, item => item != null ? item.shiftId : null, "patrol shift");
                if (shifts.ActiveShift != null)
                {
                    if (string.IsNullOrWhiteSpace(shifts.ActiveShift.unitCallsign) ||
                        string.IsNullOrWhiteSpace(shifts.ActiveShift.patrolZoneId))
                        result.missingRecordIdCount++;
                    if (patrolZones != null)
                    {
                        PatrolZone activeZone = patrolZones.GetZone(shifts.ActiveShift.patrolZoneId);
                        if (activeZone == null || !activeZone.isPlayable)
                        {
                            result.invalidPatrolZoneCount++;
                            result.issues.Add("Active shift references an unavailable patrol zone.");
                        }
                    }
                }
            }

            if (backups != null)
            {
                result.backupRequestCount = backups.Requests.Count;
                CheckUniqueIds(result, backups.Requests,
                    item => item != null ? item.requestId : null, "backup request");
            }

            if (radio != null)
            {
                result.radioEventCount = radio.Events.Count;
                CheckUniqueIds(result, radio.Events,
                    item => item != null ? item.eventId : null, "radio event");
            }

            if (storeEconomy != null)
            {
                result.storeBalance = storeEconomy.Balance;
                result.storeTransactionCount = storeEconomy.Transactions.Count;
                result.storeInventoryItemCount = storeEconomy.Inventory.Count;
                CheckUniqueIds(result, storeEconomy.Transactions,
                    item => item != null ? item.transactionId : null, "store transaction");
                if (storeEconomy.Balance < 0 || storeEconomy.Hydration < 0 || storeEconomy.Hydration > 100 ||
                    storeEconomy.Satiety < 0 || storeEconomy.Satiety > 100) result.invalidStoreDataCount++;
                foreach (StoreInventoryEntry item in storeEconomy.Inventory)
                    if (item == null || string.IsNullOrWhiteSpace(item.itemId) || item.quantity <= 0 ||
                        storeEconomy.FindProduct(item.itemId) == null)
                        result.invalidStoreDataCount++;
                foreach (StoreInventoryEntry item in storeEconomy.HomeStorage)
                    if (item == null || string.IsNullOrWhiteSpace(item.itemId) || item.quantity <= 0 ||
                        item.quantity > 999 || storeEconomy.FindProduct(item.itemId) == null)
                        result.invalidStoreDataCount++;
                foreach (StoreTransactionRecord item in storeEconomy.Transactions)
                    if (item == null || item.quantity <= 0 || item.unitPrice < 0 ||
                        (long)item.totalPrice != (long)item.unitPrice * item.quantity || item.balanceAfter < 0)
                        result.invalidStoreDataCount++;
                if (result.invalidStoreDataCount > 0)
                    result.issues.Add("Store wallet, pocket inventory, home storage, needs, or transaction data failed validation.");
            }

            if (vehicleOwnership != null)
            {
                result.vehicleRecordCount = vehicleOwnership.Records.Count;
                CheckUniqueIds(result, vehicleOwnership.Records,
                    item => item != null ? item.vehicleId : null, "vehicle ownership");
                foreach (VehicleOwnershipRecord item in vehicleOwnership.Records)
                    if (item == null || string.IsNullOrWhiteSpace(item.displayName) ||
                        string.IsNullOrWhiteSpace(item.ownershipType) || string.IsNullOrWhiteSpace(item.garageId) ||
                        string.IsNullOrWhiteSpace(item.garageSlotId) || item.fuelPercent < 0 ||
                        item.fuelPercent > 100 || item.conditionPercent < 0 ||
                        item.conditionPercent > 100 || float.IsNaN(item.odometerKm) ||
                        float.IsInfinity(item.odometerKm) || item.odometerKm < 0f)
                        result.invalidVehicleOwnershipCount++;
                if (result.invalidVehicleOwnershipCount > 0)
                    result.issues.Add("Vehicle ownership or garage records failed validation.");
            }

            result.passed = result.profileIdValid && result.profileStorageScoped &&
                result.duplicateIdCount == 0 && result.missingRecordIdCount == 0 &&
                result.invalidPatrolZoneCount == 0 && result.invalidStoreDataCount == 0 &&
                result.invalidVehicleOwnershipCount == 0;
            if (result.duplicateIdCount > 0)
                result.issues.Add("Duplicate record identifiers were found. Avoid clearing app data; preserve the profile for review.");
            if (result.missingRecordIdCount > 0)
                result.issues.Add("Some records are missing their internal record identifier.");
            if (result.missingCaseReferenceCount > 0)
                result.issues.Add("Some records have no case reference and will not appear in grouped case search.");

            Debug.Log("[SAVE INTEGRITY] " + result.Summary);
            return result;
        }

        private static bool IsProfileStorageScoped()
        {
            try
            {
                string profileRoot = Path.GetFullPath(Path.Combine(
                    Application.persistentDataPath, "Profiles")) + Path.DirectorySeparatorChar;
                string activeDirectory = Path.GetFullPath(SaveProfileContext.GetProfileDirectory()) +
                    Path.DirectorySeparatorChar;
                return activeDirectory.StartsWith(profileRoot, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static void CheckUniqueIds<T>(SaveIntegrityAuditResult result,
            IEnumerable<T> items, Func<T, string> getId, string recordType)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (T item in items)
            {
                string id = getId(item);
                if (string.IsNullOrWhiteSpace(id))
                {
                    result.missingRecordIdCount++;
                    continue;
                }
                if (!seen.Add(id))
                {
                    result.duplicateIdCount++;
                    result.issues.Add("Duplicate " + recordType + " identifier detected.");
                }
            }
        }
    }
}