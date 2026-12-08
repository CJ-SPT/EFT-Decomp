// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004144")]
public class ArmingModel
{
    [Token(Token = "0x40153D1")]
    [FieldOffset(Offset = "0x10")]
    private float _armingTime;

    [Token(Token = "0x40153D2")]
    [FieldOffset(Offset = "0x14")]
    private bool _isArmed;

    [Token(Token = "0x40153D3")]
    [FieldOffset(Offset = "0x18")]
    private float _startTime;

    [Token(Token = "0x40153D4")]
    [FieldOffset(Offset = "0x1C")]
    private float _timeToArmed;

    [Token(Token = "0x6018DFE")]
    [Address(RVA = "0x19C4D30", Offset = "0x19C3730", VA = "0x1819C4D30")]
    public void Start(float armingTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DFE token=0x6018DFE RVA=0x19C4D30");
    }

    [Token(Token = "0x6018DFF")]
    [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
    public bool IsArmed()
    {
        // Reimplemented token=0x06018DFF nativeRVA=0xBFB2E0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._isArmed;
    }

    [Token(Token = "0x6018E00")]
    [Address(RVA = "0x19C4DE0", Offset = "0x19C37E0", VA = "0x1819C4DE0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E00 token=0x6018E00 RVA=0x19C4DE0");
    }

    [Token(Token = "0x6018E01")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ArmingModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018E01 token=0x6018E01 RVA=0x6C2000");
    }
}
