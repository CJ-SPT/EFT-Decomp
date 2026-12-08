// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035A7")]
public abstract class Turnable : MonoBehaviour, IMapEditable
{
    [Token(Token = "0x20035A8")]
    public enum EState
    {
        [Token(Token = "0x40112D0")]
        TurningOn,

        [Token(Token = "0x40112D1")]
        TurningOff,

        [Token(Token = "0x40112D2")]
        On,

        [Token(Token = "0x40112D3")]
        Off,

        [Token(Token = "0x40112D4")]
        Destroyed,

        [Token(Token = "0x40112D5")]
        ConstantFlickering,

        [Token(Token = "0x40112D6")]
        SmoothOff,
    }

    [Token(Token = "0x40112CB")]
    [FieldOffset(Offset = "0x20")]
    public string Id;

    [Token(Token = "0x40112CC")]
    [FieldOffset(Offset = "0x28")]
    public int NetId;

    [Token(Token = "0x40112CD")]
    [FieldOffset(Offset = "0x2C")]
    public EState LampState;

    [Token(Token = "0x40112CE")]
    [FieldOffset(Offset = "0x30")]
    public BallisticCollider BallisticCollider;

    [Token(Token = "0x170035D5")]
    private string EFT_002EInteractive_002EIMapEditable_002EIdEditable
    {
        [Token(Token = "0x6014953")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06014953 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
        [Token(Token = "0x6014954")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014954 token=0x6014954 RVA=0x710A20"); }
    }

    [Token(Token = "0x170035D6")]
    private GameObject EFT_002EInteractive_002EIMapEditable_002EGameObject
    {
        [Token(Token = "0x6014955")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014955 token=0x6014955 RVA=0x1229920"); }
    }

    [Token(Token = "0x170035D7")]
    private string EFT_002EInteractive_002EIMapEditable_002ETypeKey
    {
        [Token(Token = "0x6014956")]
        [Address(RVA = "0x13A99A0", Offset = "0x13A83A0", VA = "0x1813A99A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014956 token=0x6014956 RVA=0x13A99A0"); }
    }

    [Token(Token = "0x170035D8")]
    public bool IsDestroyed
    {
        [Token(Token = "0x6014957")]
        [Address(RVA = "0x13A99E0", Offset = "0x13A83E0", VA = "0x1813A99E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014957 token=0x6014957 RVA=0x13A99E0"); }
    }

    [Token(Token = "0x6014958")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Obsolete("Will be removed with EFT.Interactive.MapEditableGeneratorId")]
    protected void CheckUniqueIdOnDuplicateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014958 token=0x6014958 RVA=0x6C2000");
    }

    [Token(Token = "0x6014959")]
    [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60", Slot = "8")]
    public virtual void Switch(EState switchTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014959 token=0x6014959 RVA=0x871A60");
    }

    [Token(Token = "0x601495A")]
    [Address(RVA = "0x13A99F0", Offset = "0x13A83F0", VA = "0x1813A99F0")]
    public void RegisterForNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495A token=0x601495A RVA=0x13A99F0");
    }

    [Token(Token = "0x601495B")]
    [Address(RVA = "0x13A9C50", Offset = "0x13A8650", VA = "0x1813A9C50")]
    private void OnHit(DamageInfo dInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495B token=0x601495B RVA=0x13A9C50");
    }

    [Token(Token = "0x601495C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected Turnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495C token=0x601495C RVA=0x6C3700");
    }
}
