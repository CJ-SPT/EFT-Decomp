// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.DataProviding;
using Il2CppDummyDll;

[Token(Token = "0x2000AE5")]
public class MyPlayerDynamicAudioData : IDataContainer
{
    [Token(Token = "0x40041C4")]
    [FieldOffset(Offset = "0x10")]
    private float _inOutBlendBalance;

    [Token(Token = "0x17000BEE")]
    public float InOutBlendBalance
    {
        [Token(Token = "0x6004CB3")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06004CB3 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inOutBlendBalance;
        }
        [Token(Token = "0x6004CB4")]
        [Address(RVA = "0x1E30730", Offset = "0x1E2F130", VA = "0x181E30730")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB4 token=0x6004CB4 RVA=0x1E30730"); }
    }

    [Token(Token = "0x6004CB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MyPlayerDynamicAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB5 token=0x6004CB5 RVA=0x6C2000");
    }
}
