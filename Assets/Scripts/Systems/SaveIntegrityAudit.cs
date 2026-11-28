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
            ArrestBookingBook bookings)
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

            result.passed = result.profileIdValid && result.profileStorageScoped &&
                result.duplicateIdCount == 0 && result.missingRecordIdCount == 0;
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