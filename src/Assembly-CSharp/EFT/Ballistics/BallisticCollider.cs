// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x200363A")]
public class BallisticCollider : BaseBallistic
{
    [Token(Token = "0x4011564")]
    public const int OLD_PRESET_ID = -900;

    [Token(Token = "0x4011565")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private int _presetId;

    [Token(Token = "0x4011566")]
    [FieldOffset(Offset = "0x2C")]
    public int NetId;

    [Token(Token = "0x4011567")]
    [FieldOffset(Offset = "0x30")]
    public EHitType HitType;

    [Token(Token = "0x4011568")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private MaterialType _typeOfMaterial;

    [Token(Token = "0x4011569")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<DamageInfo> m_OnHitAction;

    [Token(Token = "0x401156A")]
    [FieldOffset(Offset = "0x40")]
    public float PenetrationLevel;

    [Token(Token = "0x401156B")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 1f)]
    public float PenetrationChance;

    [Token(Token = "0x401156C")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 1f)]
    public float RicochetChance;

    [Token(Token = "0x401156D")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 1f)]
    public float FragmentationChance;

    [Token(Token = "0x401156E")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float TrajectoryDeviationChance;

    [Token(Token = "0x401156F")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float TrajectoryDeviation;

    [Token(Token = "0x17003672")]
    public MaterialType TypeOfMaterial
    {
        [Token(Token = "0x6014C79")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x06014C79 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._typeOfMaterial;
        }
        [Token(Token = "0x6014C7A")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        set
        {
            // Reimplemented token=0x06014C7A nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._typeOfMaterial = value;
        }
    }

    [Token(Token = "0x14000422")]
    public event Action<DamageInfo> OnHitAction
    {
        [Token(Token = "0x6014C75")]
        [Address(RVA = "0x1404D60", Offset = "0x1403760", VA = "0x181404D60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C75 token=0x6014C75 RVA=0x1404D60"); }
        [Token(Token = "0x6014C76")]
        [Address(RVA = "0x1404E70", Offset = "0x1403870", VA = "0x181404E70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C76 token=0x6014C76 RVA=0x1404E70"); }
    }

    [Token(Token = "0x6014C77")]
    [Address(RVA = "0x1404F80", Offset = "0x1403980", VA = "0x181404F80", Slot = "7")]
    public virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C77 token=0x6014C77 RVA=0x1404F80");
    }

    [Token(Token = "0x6014C78")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "5")]
    public override BallisticCollider Get(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C78 token=0x6014C78 RVA=0xCE87D0");
    }

    [Token(Token = "0x6014C7B")]
    [Address(RVA = "0x1404F90", Offset = "0x1403990", VA = "0x181404F90", Slot = "8")]
    public virtual PlayerHitInfo ApplyHit(DamageInfo damageInfo, ShotId shotID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C7B token=0x6014C7B RVA=0x1404F90");
    }

    [Token(Token = "0x6014C7C")]
    [Address(RVA = "0x1405040", Offset = "0x1403A40", VA = "0x181405040")]
    public bool IsUnsetup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C7C token=0x6014C7C RVA=0x1405040");
    }

    [Token(Token = "0x6014C7D")]
    [Address(RVA = "0x14050C0", Offset = "0x1403AC0", VA = "0x1814050C0", Slot = "9")]
    public virtual bool Deflects(float _hitCosDirectionToNormal, Shot shot, Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C7D token=0x6014C7D RVA=0x14050C0");
    }

    [Token(Token = "0x6014C7E")]
    [Address(RVA = "0x1405220", Offset = "0x1403C20", VA = "0x181405220", Slot = "10")]
    public virtual bool IsPenetrated(Shot shot, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C7E token=0x6014C7E RVA=0x1405220");
    }

    [Token(Token = "0x6014C7F")]
    [Address(RVA = "0x14052D0", Offset = "0x1403CD0", VA = "0x1814052D0", Slot = "6")]
    public override void TakeSettingsFrom(BaseBallistic collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C7F token=0x6014C7F RVA=0x14052D0");
    }

    [Token(Token = "0x6014C80")]
    [Address(RVA = "0x1405380", Offset = "0x1403D80", VA = "0x181405380", Slot = "11")]
    public virtual void UnsubscribeHitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C80 token=0x6014C80 RVA=0x1405380");
    }

    [Token(Token = "0x6014C81")]
    [Address(RVA = "0x14053E0", Offset = "0x1403DE0", VA = "0x1814053E0")]
    public int FindPresetIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C81 token=0x6014C81 RVA=0x14053E0");
    }

    [Token(Token = "0x6014C82")]
    [Address(RVA = "0x1405470", Offset = "0x1403E70", VA = "0x181405470")]
    public static int FindPresetIndex(BallisticCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C82 token=0x6014C82 RVA=0x1405470");
    }

    [Token(Token = "0x6014C83")]
    [Address(RVA = "0x1405500", Offset = "0x1403F00", VA = "0x181405500")]
    public BallisticCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C83 token=0x6014C83 RVA=0x1405500");
    }
}
