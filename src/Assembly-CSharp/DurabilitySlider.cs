// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000CCD")]
public sealed class DurabilitySlider : Slider
{
    [Token(Token = "0x4004C44")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4004C45")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private Sprite _backgroundDangerZone;

    [Token(Token = "0x4004C46")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private Sprite _backgroundDefault;

    [Token(Token = "0x4004C47")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Image _fill;

    [Token(Token = "0x4004C48")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Image _fillWear;

    [Token(Token = "0x4004C49")]
    [FieldOffset(Offset = "0x190")]
    [SerializeField]
    private Sprite _fillDangerZone;

    [Token(Token = "0x4004C4A")]
    [FieldOffset(Offset = "0x198")]
    [SerializeField]
    private Sprite _fillDefault;

    [Token(Token = "0x4004C4B")]
    [FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private GameObject _glow;

    [Token(Token = "0x4004C4C")]
    [FieldOffset(Offset = "0x1A8")]
    [SerializeField]
    private GameObject _repairRequiredIcon;

    [Token(Token = "0x4004C4D")]
    [FieldOffset(Offset = "0x1B0")]
    [CompilerGenerated]
    private float DurabilityThreshold__BackingField;

    [Token(Token = "0x4004C4E")]
    [FieldOffset(Offset = "0x1B4")]
    private bool _showDurability;

    [Token(Token = "0x17000D6D")]
    public bool ShowDurability
    {
        [Token(Token = "0x600587D")]
        [Address(RVA = "0x1F2C070", Offset = "0x1F2AA70", VA = "0x181F2C070")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600587D token=0x600587D RVA=0x1F2C070"); }
    }

    [Token(Token = "0x17000D6E")]
    private float DurabilityThreshold
    {
        [Token(Token = "0x600587E")]
        [Address(RVA = "0x10B93C0", Offset = "0x10B7DC0", VA = "0x1810B93C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600587E nativeRVA=0x10B93C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DurabilityThreshold__BackingField;
        }
        [Token(Token = "0x600587F")]
        [Address(RVA = "0x1F2C110", Offset = "0x1F2AB10", VA = "0x181F2C110")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600587F nativeRVA=0x1F2C110.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DurabilityThreshold__BackingField = value;
        }
    }

    [Token(Token = "0x6005880")]
    [Address(RVA = "0x1F2C120", Offset = "0x1F2AB20", VA = "0x181F2C120", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005880 token=0x6005880 RVA=0x1F2C120");
    }

    [Token(Token = "0x6005881")]
    [Address(RVA = "0x1F2C180", Offset = "0x1F2AB80", VA = "0x181F2C180")]
    internal void Init(RepairableComponent repairable, float durabilityThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005881 token=0x6005881 RVA=0x1F2C180");
    }

    [Token(Token = "0x6005882")]
    [Address(RVA = "0x1F2C290", Offset = "0x1F2AC90", VA = "0x181F2C290")]
    internal void UpdateValue(float durability)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005882 token=0x6005882 RVA=0x1F2C290");
    }

    [Token(Token = "0x6005883")]
    [Address(RVA = "0x1F2C3D0", Offset = "0x1F2ADD0", VA = "0x181F2C3D0")]
    private void SetDangerZone(bool inDangerZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005883 token=0x6005883 RVA=0x1F2C3D0");
    }

    [Token(Token = "0x6005884")]
    [Address(RVA = "0x1F2C5C0", Offset = "0x1F2AFC0", VA = "0x181F2C5C0")]
    public DurabilitySlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005884 token=0x6005884 RVA=0x1F2C5C0");
    }
}
