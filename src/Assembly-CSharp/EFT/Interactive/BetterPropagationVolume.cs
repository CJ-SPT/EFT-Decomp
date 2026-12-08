// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035E3")]
public class BetterPropagationVolume : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x401140A")]
    [FieldOffset(Offset = "0x20")]
    public BoxCollider Collider;

    [Token(Token = "0x401140B")]
    [FieldOffset(Offset = "0x28")]
    public bool MutuallyExclusive;

    [Token(Token = "0x401140C")]
    [FieldOffset(Offset = "0x2C")]
    public EVolumeRelations SelfRelation;

    [Token(Token = "0x401140D")]
    [FieldOffset(Offset = "0x30")]
    public bool IsIsolated;

    [Token(Token = "0x401140E")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float SelfOcclusionIntensity;

    [Token(Token = "0x401140F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _decayEnabled;

    [Token(Token = "0x4011410")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4011411")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public EVolumeRelationsMask SelfRelationMask;

    [Token(Token = "0x4011412")]
    [FieldOffset(Offset = "0x50")]
    public List<VolumeConnection> Connections;

    [Token(Token = "0x4011413")]
    [FieldOffset(Offset = "0x58")]
    public Vector4 PropagationDistance;

    [Token(Token = "0x17003636")]
    public string Description
    {
        [Token(Token = "0x6014AE6")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014AE6 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x6014AE7")]
    [Address(RVA = "0x13C31F0", Offset = "0x13C1BF0", VA = "0x1813C31F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AE7 token=0x6014AE7 RVA=0x13C31F0");
    }

    [Token(Token = "0x6014AE8")]
    [Address(RVA = "0x13C3360", Offset = "0x13C1D60", VA = "0x1813C3360", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AE8 token=0x6014AE8 RVA=0x13C3360");
    }

    [Token(Token = "0x6014AE9")]
    [Address(RVA = "0x13C36F0", Offset = "0x13C20F0", VA = "0x1813C36F0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AE9 token=0x6014AE9 RVA=0x13C36F0");
    }

    [Token(Token = "0x6014AEA")]
    [Address(RVA = "0x13C3970", Offset = "0x13C2370", VA = "0x1813C3970")]
    public EVolumeRelationsMask GetRelation(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AEA token=0x6014AEA RVA=0x13C3970");
    }

    [Token(Token = "0x6014AEB")]
    [Address(RVA = "0x13C3CD0", Offset = "0x13C26D0", VA = "0x1813C3CD0")]
    public float Audibility(Vector3 globalPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AEB token=0x6014AEB RVA=0x13C3CD0");
    }

    [Token(Token = "0x6014AEC")]
    [Address(RVA = "0x13C3DF0", Offset = "0x13C27F0", VA = "0x1813C3DF0")]
    public float ConnectionAudibility(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AEC token=0x6014AEC RVA=0x13C3DF0");
    }

    [Token(Token = "0x6014AED")]
    [Address(RVA = "0x13C4140", Offset = "0x13C2B40", VA = "0x1813C4140")]
    public bool UseManualAudibilitySettings(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AED token=0x6014AED RVA=0x13C4140");
    }

    [Token(Token = "0x6014AEE")]
    [Address(RVA = "0x13C43C0", Offset = "0x13C2DC0", VA = "0x1813C43C0")]
    private float LocalAudibility(Vector3 localPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AEE token=0x6014AEE RVA=0x13C43C0");
    }

    [Token(Token = "0x6014AEF")]
    [Address(RVA = "0x13C47C0", Offset = "0x13C31C0", VA = "0x1813C47C0")]
    public static RelationParameters GetRelationByPosition(Vector3 listenerPosition, Vector3 sourcePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AEF token=0x6014AEF RVA=0x13C47C0");
    }

    [Token(Token = "0x6014AF0")]
    [Address(RVA = "0x13C4960", Offset = "0x13C3360", VA = "0x1813C4960")]
    public static RelationParameters GetRelation(
        [CanBeNull] Player player,
        [CanBeNull] IPlayer sourcePlayer,
        Vector3 lPosition,
        Vector3 sPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF0 token=0x6014AF0 RVA=0x13C4960");
    }

    [Token(Token = "0x6014AF1")]
    [Address(RVA = "0x13C4E80", Offset = "0x13C3880", VA = "0x1813C4E80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF1 token=0x6014AF1 RVA=0x13C4E80");
    }

    [Token(Token = "0x6014AF2")]
    [Address(RVA = "0x13C5090", Offset = "0x13C3A90", VA = "0x1813C5090")]
    [ContextMenu("ConvertEnums")]
    private void ConvertEnums()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF2 token=0x6014AF2 RVA=0x13C5090");
    }

    [Token(Token = "0x6014AF3")]
    [Address(RVA = "0x13C5430", Offset = "0x13C3E30", VA = "0x1813C5430")]
    public BetterPropagationVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF3 token=0x6014AF3 RVA=0x13C5430");
    }

    [Token(Token = "0x6014AF4")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF4 token=0x6014AF4 RVA=0x8209B0");
    }

    [Token(Token = "0x6014AF5")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AF5 token=0x6014AF5 RVA=0x820A50");
    }
}
