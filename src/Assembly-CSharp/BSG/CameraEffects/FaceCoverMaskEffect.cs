// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.CameraEffects;

[Token(Token = "0x20012F2")]
public class FaceCoverMaskEffect : MonoBehaviour, ITextureMaskHolder, IFaceCoverMaskEffect
{
    [Token(Token = "0x40072D9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<FaceCoverMask> _masks;

    [Token(Token = "0x40072DA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TextureMask _textureMask;

    [Token(Token = "0x40072DB")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<FaceCoverMaskComponent.EFaceCoverMask, Texture> _maskDictionary;

    [Token(Token = "0x40072DC")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool On__BackingField;

    [Token(Token = "0x40072DD")]
    [FieldOffset(Offset = "0x39")]
    [CompilerGenerated]
    private bool LastMaskNotNone__BackingField;

    [Token(Token = "0x1700127F")]
    public bool On
    {
        [Token(Token = "0x6007AED")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007AED nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On__BackingField;
        }
        [Token(Token = "0x6007AEE")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007AEE nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.On__BackingField = value;
        }
    }

    [Token(Token = "0x17001280")]
    public bool LastMaskNotNone
    {
        [Token(Token = "0x6007AEF")]
        [Address(RVA = "0x1AAF3F0", Offset = "0x1AADDF0", VA = "0x181AAF3F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007AEF nativeRVA=0x1AAF3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastMaskNotNone__BackingField;
        }
        [Token(Token = "0x6007AF0")]
        [Address(RVA = "0x1AAF400", Offset = "0x1AADE00", VA = "0x181AAF400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007AF0 nativeRVA=0x1AAF400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastMaskNotNone__BackingField = value;
        }
    }

    [Token(Token = "0x17001281")]
    public bool Enabled
    {
        [Token(Token = "0x6007AF1")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF1 token=0x6007AF1 RVA=0x8209B0"); }
        [Token(Token = "0x6007AF2")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF2 token=0x6007AF2 RVA=0x820A50"); }
    }

    [Token(Token = "0x6007AF3")]
    [Address(RVA = "0x226ED40", Offset = "0x226D740", VA = "0x18226ED40", Slot = "9")]
    public void SetMask(FaceCoverMaskComponent.EFaceCoverMask mask, float maskSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF3 token=0x6007AF3 RVA=0x226ED40");
    }

    [Token(Token = "0x6007AF4")]
    [Address(RVA = "0x226EE40", Offset = "0x226D840", VA = "0x18226EE40", Slot = "8")]
    public void SetOn(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF4 token=0x6007AF4 RVA=0x226EE40");
    }

    [Token(Token = "0x6007AF5")]
    [Address(RVA = "0x226EEA0", Offset = "0x226D8A0", VA = "0x18226EEA0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF5 token=0x6007AF5 RVA=0x226EEA0");
    }

    [Token(Token = "0x6007AF6")]
    [Address(RVA = "0x226EEB0", Offset = "0x226D8B0", VA = "0x18226EEB0")]
    private void CreateMaskDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF6 token=0x6007AF6 RVA=0x226EEB0");
    }

    [Token(Token = "0x6007AF7")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FaceCoverMaskEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF7 token=0x6007AF7 RVA=0x6C3700");
    }
}
