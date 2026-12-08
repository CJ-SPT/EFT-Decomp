// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200054D")]
public class PatrolPointChooserGroup : PatrolPointChooserBasic
{
    [Serializable]
    [Token(Token = "0x200054E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001D22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001D23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<PatrolWay, bool> _003C_003E9__5_2;

        [Token(Token = "0x4001D24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<PatrolWay, bool> _003C_003E9__5_0;

        [Token(Token = "0x60027A1")]
        [Address(RVA = "0x1AF5B70", Offset = "0x1AF4570", VA = "0x181AF5B70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A1 token=0x60027A1 RVA=0x1AF5B70");
        }

        [Token(Token = "0x60027A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A2 token=0x60027A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60027A3")]
        [Address(RVA = "0x73C890", Offset = "0x73B290", VA = "0x18073C890")]
        internal bool _003CTryToFindWay_003Eb__5_2(PatrolWay x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A3 token=0x60027A3 RVA=0x73C890");
        }

        [Token(Token = "0x60027A4")]
        [Address(RVA = "0x73C890", Offset = "0x73B290", VA = "0x18073C890")]
        internal bool _003CTryToFindWay_003Eb__5_0(PatrolWay x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A4 token=0x60027A4 RVA=0x73C890");
        }
    }

    [Token(Token = "0x200054F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4001D25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PatrolPointChooserGroup _003C_003E4__this;

        [Token(Token = "0x4001D26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int minSubTargets;

        [Token(Token = "0x4001D27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PatrolPointFilterDelegate pointFilter;

        [Token(Token = "0x60027A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A5 token=0x60027A5 RVA=0x6C2000");
        }

        [Token(Token = "0x60027A6")]
        [Address(RVA = "0x1AF5C10", Offset = "0x1AF4610", VA = "0x181AF5C10")]
        internal bool _003CFindNextPoint_003Eb__0(PatrolPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A6 token=0x60027A6 RVA=0x1AF5C10");
        }
    }

    [Token(Token = "0x4001D20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private float _minPointsDist;

    [Token(Token = "0x4001D21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _maxPointsDist;

    [Token(Token = "0x600279C")]
    [Address(RVA = "0x1AF3FB0", Offset = "0x1AF29B0", VA = "0x181AF3FB0")]
    public PatrolPointChooserGroup(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600279C token=0x600279C RVA=0x1AF3FB0");
    }

    [Token(Token = "0x600279D")]
    [Address(RVA = "0x1AF3FD0", Offset = "0x1AF29D0", VA = "0x181AF3FD0", Slot = "5")]
    public override PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600279D token=0x600279D RVA=0x1AF3FD0");
    }

    [Token(Token = "0x600279E")]
    [Address(RVA = "0x1AF4A10", Offset = "0x1AF3410", VA = "0x181AF4A10")]
    private List<PatrolPoint> GetFilteredPoints(List<PatrolPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600279E token=0x600279E RVA=0x1AF4A10");
    }

    [Token(Token = "0x600279F")]
    [Address(RVA = "0x1AF4D30", Offset = "0x1AF3730", VA = "0x181AF4D30", Slot = "8")]
    protected override bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600279F token=0x600279F RVA=0x1AF4D30");
    }

    [Token(Token = "0x60027A0")]
    [Address(RVA = "0x1AF5A60", Offset = "0x1AF4460", VA = "0x181AF5A60")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__5_1(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027A0 token=0x60027A0 RVA=0x1AF5A60");
    }
}
