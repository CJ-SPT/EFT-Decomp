// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002753")]
[CreateAssetMenu]
public class FogRemapDataV2 : ScriptableObject
{
    [Token(Token = "0x400DC01")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_OnChange;

    [Token(Token = "0x400DC02")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private FogRemapRecordV2 _record;

    [Token(Token = "0x1700239A")]
    public FogRemapRecordV2 Record
    {
        [Token(Token = "0x600F5B8")]
        [Address(RVA = "0xE1D6C0", Offset = "0xE1C0C0", VA = "0x180E1D6C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B8 token=0x600F5B8 RVA=0xE1D6C0"); }
        [Token(Token = "0x600F5B9")]
        [Address(RVA = "0xE1D700", Offset = "0xE1C100", VA = "0x180E1D700")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B9 token=0x600F5B9 RVA=0xE1D700"); }
    }

    [Token(Token = "0x140002E1")]
    public event Action OnChange
    {
        [Token(Token = "0x600F5BA")]
        [Address(RVA = "0xE1D7A0", Offset = "0xE1C1A0", VA = "0x180E1D7A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5BA token=0x600F5BA RVA=0xE1D7A0"); }
        [Token(Token = "0x600F5BB")]
        [Address(RVA = "0xE1D890", Offset = "0xE1C290", VA = "0x180E1D890")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5BB token=0x600F5BB RVA=0xE1D890"); }
    }

    [Token(Token = "0x600F5BC")]
    [Address(RVA = "0xE1D980", Offset = "0xE1C380", VA = "0x180E1D980")]
    public float RemapFogValue(float fog, float hour, out FogRemapRecordV2Result interpolatedParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5BC token=0x600F5BC RVA=0xE1D980");
    }

    [Token(Token = "0x600F5BD")]
    [Address(RVA = "0xE1DF60", Offset = "0xE1C960", VA = "0x180E1DF60")]
    public FogRemapDataV2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5BD token=0x600F5BD RVA=0xE1DF60");
    }
}
