// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200025A")]
public sealed class VolumeTime : VolumeParameter<float>
{
    [Token(Token = "0x200025B")]
    private sealed class TimeState : State
    {
        [Token(Token = "0x200025C")]
        private readonly struct Step
        {
            [Token(Token = "0x4001013")]
            [FieldOffset(Offset = "0x0")]
            public readonly float Value;

            [Token(Token = "0x4001014")]
            [FieldOffset(Offset = "0x4")]
            public readonly float Opacity;

            [Token(Token = "0x4001015")]
            [FieldOffset(Offset = "0x8")]
            public readonly bool Add;

            [Token(Token = "0x6001068")]
            [Address(RVA = "0x4B55E10", Offset = "0x4B54810", VA = "0x184B55E10")]
            public Step(float value, float opacity, bool add)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001068 token=0x6001068 RVA=0x4B55E10");
            }
        }

        [Token(Token = "0x4001012")]
        [FieldOffset(Offset = "0x18")]
        private readonly List<Step> _steps;

        [Token(Token = "0x6001064")]
        [Address(RVA = "0x4B559B0", Offset = "0x4B543B0", VA = "0x184B559B0", Slot = "5")]
        public override void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001064 token=0x6001064 RVA=0x4B559B0");
        }

        [Token(Token = "0x6001065")]
        [Address(RVA = "0x4B55A00", Offset = "0x4B54400", VA = "0x184B55A00", Slot = "6")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001065 token=0x6001065 RVA=0x4B55A00");
        }

        [Token(Token = "0x6001066")]
        [Address(RVA = "0x4B55B60", Offset = "0x4B54560", VA = "0x184B55B60", Slot = "7")]
        public override float Resolve(float baseline)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001066 token=0x6001066 RVA=0x4B55B60");
        }

        [Token(Token = "0x6001067")]
        [Address(RVA = "0x4B55D40", Offset = "0x4B54740", VA = "0x184B55D40")]
        public TimeState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001067 token=0x6001067 RVA=0x4B55D40");
        }
    }

    [Token(Token = "0x6001061")]
    [Address(RVA = "0x4B556D0", Offset = "0x4B540D0", VA = "0x184B556D0")]
    public VolumeTime(float value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001061 token=0x6001061 RVA=0x4B556D0");
    }

    [Token(Token = "0x6001062")]
    [Address(RVA = "0x4B55740", Offset = "0x4B54140", VA = "0x184B55740", Slot = "5")]
    internal override VolumeParameter.State CreateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001062 token=0x6001062 RVA=0x4B55740");
    }

    [Token(Token = "0x6001063")]
    [Address(RVA = "0x4B55830", Offset = "0x4B54230", VA = "0x184B55830", Slot = "6")]
    internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001063 token=0x6001063 RVA=0x4B55830");
    }
}
