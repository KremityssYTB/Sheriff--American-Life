using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class FictionalRecordExportEntry
    {
        public string recordType;
        public string recordId;
        public string caseId;
        public string status;
        public string recordedAt;
        public int amount;
    }

    [Serializable]
    public sealed class FictionalRecordExportSnapshot
    {
        public int version = 1;
        public string createdAtUtc;
        public string profileId;
        public int totalRecords;
        public List<FictionalRecordExportEntry> records = new List<FictionalRecordExportEntry>();
    }

    /// <summary>
    /// Builds a privacy-minimized JSON snapshot of fictional gameplay ledgers.
    /// Free-text narratives, names, license/plate/ID values, precise positions, and file paths are excluded.
    /// </summary>
    public static class FictionalRecordExportService
    {
        public static string BuildJson(
            IncidentReportBook reports,
            WitnessStatementBook witnesses,
            DispatchCallManager dispatch,
            TrafficCitationBook citations,
            ArrestBookingBook bookings)
        {
            var snapshot = new FictionalRecordExportSnapshot
            {
                createdAtUtc = DateTime.UtcNow.ToString("o"),
                profileId = SaveProfileContext.ActiveProfileId
            };

            if (reports != null)
                foreach (IncidentReport item in reports.Reports)
                    if (item != null)
                        Add(snapshot, "REPORT", item.incidentNumber, item.caseId,
                            "Report", item.recordedAt, 0);

            if (witnesses != null)
                foreach (WitnessStatement item in witnesses.Statements)
                    if (item != null)
                        Add(snapshot, "WITNESS", item.statementId, item.caseId,
                            "Statement", item.recordedAt, 0);

            if (dispatch != null)
                foreach (DispatchCall item in dispatch.Calls)
                    if (item != null)
                        Add(snapshot, "DISPATCH", item.callId, item.caseId,
                            item.status.ToString(), item.receivedAtGameTime, 0);

            if (citations != null)
                foreach (TrafficCitation item in citations.Citations)
                    if (item != null)
                        Add(snapshot, "CITATION", item.citationNumber, item.caseId,
                            item.paymentStatus.ToString(), item.issuedAt, item.fineAmount);

            if (bookings != null)
                foreach (ArrestBookingRecord item in bookings.Records)
                    if (item != null)
                        Add(snapshot, "BOOKING", item.bookingId, item.caseId,
                            item.status.ToString(), item.arrestedAt, 0);

            snapshot.totalRecords = snapshot.records.Count;
            return JsonUtility.ToJson(snapshot, true);
        }

        private static string AnonymizeCaseId(string caseId)
        {
            if (string.IsNullOrWhiteSpace(caseId)) return string.Empty;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(caseId));
                var builder = new StringBuilder("CASE-");
                for (int i = 0; i < 8; i++) builder.Append(hash[i].ToString("X2"));
                return builder.ToString();
            }
        }

        private static void Add(FictionalRecordExportSnapshot snapshot, string type,
            string recordId, string caseId, string status, string recordedAt, int amount)
        {
            snapshot.records.Add(new FictionalRecordExportEntry
            {
                recordType = type,
                recordId = recordId,
                caseId = AnonymizeCaseId(caseId),
                status = status,
                recordedAt = recordedAt,
                amount = amount
            });
        }
    }
}