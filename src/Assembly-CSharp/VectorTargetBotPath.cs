// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000538")]
public class VectorTargetBotPath : AbstractBotPath
{
    [Token(Token = "0x4001CC6")]
    [FieldOffset(Offset = "0x40")]
    public new string DebugInfo;

    [Token(Token = "0x4001CC7")]
    [FieldOffset(Offset = "0x48")]
    private readonly VectorTargetPoint _lastPoint;

    [Token(Token = "0x4001CC8")]
    [FieldOffset(Offset = "0x50")]
    private readonly Action<IPathTargetPoint> _endPathCallback;

    [Token(Token = "0x4001CC9")]
    [FieldOffset(Offset = "0x58")]
    private bool _isComleted;

    [Token(Token = "0x1700063E")]
    public override IPathTargetPoint TargetPoint
    {
        [Token(Token = "0x6002717")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002717 token=0x6002717 RVA=0x718780"); }
    }

    [Token(Token = "0x6002718")]
    [Address(RVA = "0x1AE5CE0", Offset = "0x1AE46E0", VA = "0x181AE5CE0")]
    public VectorTargetBotPath(Vector3[] path, Action<IPathTargetPoint> endPathCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002718 token=0x6002718 RVA=0x1AE5CE0");
    }

    [Token(Token = "0x6002719")]
    [Address(RVA = "0x1AE5EB0", Offset = "0x1AE48B0", VA = "0x181AE5EB0", Slot = "5")]
    public override void DrawSelectedGizmosWay(float upCoef, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002719 token=0x6002719 RVA=0x1AE5EB0");
    }

    [Token(Token = "0x600271A")]
    [Address(RVA = "0x1AE6290", Offset = "0x1AE4C90", VA = "0x181AE6290", Slot = "6")]
    public override void DrawDebugWay(float upCoef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600271A token=0x600271A RVA=0x1AE6290");
    }

    [Token(Token = "0x600271B")]
    [Address(RVA = "0x1AE6520", Offset = "0x1AE4F20", VA = "0x181AE6520", Slot = "7")]
    public override void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600271B token=0x600271B RVA=0x1AE6520");
    }

    [Token(Token = "0x600271C")]
    [Address(RVA = "0x1AE6560", Offset = "0x1AE4F60", VA = "0x181AE6560", Slot = "8")]
    public override bool IsSame(Vector3 target, Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600271C token=0x600271C RVA=0x1AE6560");
    }

    [Token(Token = "0x600271D")]
    [Address(RVA = "0x1AE65E0", Offset = "0x1AE4FE0", VA = "0x181AE65E0", Slot = "9")]
    public override bool IsSame(IAICorePointLink target, Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600271D token=0x600271D RVA=0x1AE65E0");
    }
}
