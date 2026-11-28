using System;
using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Session-only, non-sensitive summary of local save operations.</summary>
    public static class LocalSaveDiagnostics
    {
        private static int successfulLoads;
        private static int missingLoads;
        private static int successfulWrites;
        private static int failedOperations;
        private static int migratedFiles;
        private static string lastIssue = string.Empty;
        private static string lastAuditSummary = string.Empty;

        public static string Summary
        {
            get
            {
                string state = failedOperations > 0 ? "CHECK REQUIRED - KEEP APP DATA" : "OK";
                return "SAVE " + state + "  |  LOADS " + successfulLoads +
                    "  |  EMPTY " + missingLoads + "  |  WRITES " + successfulWrites + "  |  MIGRATED " + migratedFiles +
                    "  |  PROFILE " + SaveProfileContext.ActiveProfileId +
                    (string.IsNullOrEmpty(lastAuditSummary) ? "" : "  |  " + lastAuditSummary);
            }
        }

        public static string LastIssue => lastIssue;

        internal static void RecordLoad(bool loaded, bool missing)
        {
            if (loaded) successfulLoads++;
            else if (missing) missingLoads++;
        }

        internal static void RecordWrite(bool saved)
        {
            if (saved) successfulWrites++;
            else RecordIssue("A local save could not be written.");
        }

        internal static void RecordMigration()
        {
            migratedFiles++;
        }

        internal static void RecordIssue(string message)
        {
            failedOperations++;
            lastIssue = string.IsNullOrWhiteSpace(message)
                ? "A local save operation needs attention."
                : message;
            Debug.LogWarning("[SAVE DIAGNOSTICS] " + lastIssue);
        }

        public static void RecordAudit(SaveIntegrityAuditResult result)
        {
            if (result == null) return;
            lastAuditSummary = result.Summary;
            if (result.duplicateIdCount > 0 || result.missingRecordIdCount > 0 || result.invalidPatrolZoneCount > 0 || result.invalidStoreDataCount > 0 || !result.profileStorageScoped)
                RecordIssue("The save integrity audit found a record or profile issue. Preserve app data for review.");
        }

        public static void ResetSessionCounters()
        {
            successfulLoads = 0;
            missingLoads = 0;
            successfulWrites = 0;
            failedOperations = 0;
            migratedFiles = 0;
            lastIssue = string.Empty;
            lastAuditSummary = string.Empty;
        }
    }
}