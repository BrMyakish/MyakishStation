// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.FixedPoint;
using Content.Shared._Shitmed.Medical.Surgery.Wounds;
using Content.Shared._Shitmed.Targeting;
using Robust.Shared.Serialization;

namespace Content.Shared.MedicalRecords;

/// <summary>A medical record stored alongside the general station record.</summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalRecord
{
    [DataField]
    public List<MedicalReport> Reports = new();
}

/// <summary>A point-in-time snapshot. Reports are append-only in normal console usage.</summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalReport
{
    [DataField] public TimeSpan AddTime;
    [DataField] public string Source = string.Empty;
    [DataField] public string Author = string.Empty;
    [DataField] public string PatientName = string.Empty;
    [DataField] public float Temperature;
    [DataField] public float BloodLevel;
    [DataField] public FixedPoint2 VitalDamage;
    [DataField] public Dictionary<TargetBodyPart, WoundableSeverity> Body = new();
    [DataField] public Dictionary<TargetBodyPart, bool> Bleeding = new();
    [DataField] public List<MedicalTraumaEntry> Traumas = new();
    [DataField] public List<MedicalOrganEntry> Organs = new();
    [DataField] public List<MedicalChemicalEntry> Chemicals = new();
}

[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalTraumaEntry
{
    [DataField] public string Part = string.Empty;
    [DataField] public string TraumaType = string.Empty;
    [DataField] public FixedPoint2 Severity;
    [DataField] public string? SeverityDetails;
}

[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalOrganEntry
{
    [DataField] public string Name = string.Empty;
    [DataField] public FixedPoint2 Integrity;
    [DataField] public FixedPoint2 IntegrityCap;
    [DataField] public string Severity = string.Empty;
}

[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalChemicalEntry
{
    [DataField] public string Container = string.Empty;
    [DataField] public List<MedicalReagentEntry> Reagents = new();
}

[Serializable, NetSerializable, DataRecord]
public sealed partial record MedicalReagentEntry
{
    [DataField] public string Reagent = string.Empty;
    [DataField] public FixedPoint2 Amount;
}
