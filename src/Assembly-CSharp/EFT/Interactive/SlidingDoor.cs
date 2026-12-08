// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003595")]
public class SlidingDoor : Door
{
    [Token(Token = "0x4011253")]
    [FieldOffset(Offset = "0x268")]
    public AnimationCurve CustomProgressCurve;

    [Token(Token = "0x4011254")]
    [FieldOffset(Offset = "0x270")]
    public Vector3 ShutPosition;

    [Token(Token = "0x4011255")]
    [FieldOffset(Offset = "0x27C")]
    public Vector3 OpenPosition;

    [Token(Token = "0x170035AA")]
    public override float CurrentAngle
    {
        [Token(Token = "0x60148C0")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C0 token=0x60148C0 RVA=0x8094C0"); }
        [Token(Token = "0x60148C1")]
        [Address(RVA = "0x139EE70", Offset = "0x139D870", VA = "0x18139EE70", Slot = "30")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C1 token=0x60148C1 RVA=0x139EE70"); }
    }

    [Token(Token = "0x170035AB")]
    public override AnimationCurve ProgressCurve
    {
        [Token(Token = "0x60148C3")]
        [Address(RVA = "0x80A460", Offset = "0x808E60", VA = "0x18080A460", Slot = "37")]
        get
        {
            // Reimplemented token=0x060148C3 nativeRVA=0x80A460.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomProgressCurve;
        }
    }

    [Token(Token = "0x60148C2")]
    [Address(RVA = "0x139EE70", Offset = "0x139D870", VA = "0x18139EE70")]
    private void ProcessAngleAsShift(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C2 token=0x60148C2 RVA=0x139EE70");
    }

    [Token(Token = "0x60148C4")]
    [Address(RVA = "0x137D7F0", Offset = "0x137C1F0", VA = "0x18137D7F0")]
    public SlidingDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C4 token=0x60148C4 RVA=0x137D7F0");
    }
}
