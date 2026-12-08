// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003772")]
public class SimpleEffectIcon : MonoBehaviour
{
    [Token(Token = "0x4011CCF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int StackCount__BackingField;

    [Token(Token = "0x4011CD0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4011CD1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TextMeshProUGUI _stackCount;

    [Token(Token = "0x1700377C")]
    public int StackCount
    {
        [Token(Token = "0x60153F3")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060153F3 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StackCount__BackingField;
        }
        [Token(Token = "0x60153F4")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060153F4 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StackCount__BackingField = value;
        }
    }

    [Token(Token = "0x60153F5")]
    [Address(RVA = "0x149FCB0", Offset = "0x149E6B0", VA = "0x18149FCB0")]
    public void SetSprite(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F5 token=0x60153F5 RVA=0x149FCB0");
    }

    [Token(Token = "0x60153F6")]
    [Address(RVA = "0x149FCD0", Offset = "0x149E6D0", VA = "0x18149FCD0")]
    public void SetCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F6 token=0x60153F6 RVA=0x149FCD0");
    }

    [Token(Token = "0x60153F7")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SimpleEffectIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153F7 token=0x60153F7 RVA=0x6C3700");
    }
}
