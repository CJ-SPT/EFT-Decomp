// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000240")]
public sealed class VolumeChoice<T> : VolumeParameter<T>
{
    [Token(Token = "0x2000241")]
    private sealed class ChoiceState : State
    {
        [Token(Token = "0x4000FB8")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private T Value__BackingField;

        [Token(Token = "0x4000FB9")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool Selected__BackingField;

        [Token(Token = "0x1700066D")]
        public T Value
        {
            [Token(Token = "0x6000FCF")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCF token=0x6000FCF RVA=unavailable"); }
            [Token(Token = "0x6000FD0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD0 token=0x6000FD0 RVA=unavailable");
            }
        }

        [Token(Token = "0x1700066E")]
        public bool Selected
        {
            [Token(Token = "0x6000FD1")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD1 token=0x6000FD1 RVA=unavailable"); }
            [Token(Token = "0x6000FD2")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD2 token=0x6000FD2 RVA=unavailable");
            }
        }

        [Token(Token = "0x6000FD3")]
        public override void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD3 token=0x6000FD3 RVA=unavailable");
        }

        [Token(Token = "0x6000FD4")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD4 token=0x6000FD4 RVA=unavailable");
        }

        [Token(Token = "0x6000FD5")]
        public override T Resolve(T baseline)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD5 token=0x6000FD5 RVA=unavailable");
        }

        [Token(Token = "0x6000FD6")]
        public ChoiceState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD6 token=0x6000FD6 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700066C")]
    public override bool IsChoice
    {
        [Token(Token = "0x6000FCB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCB token=0x6000FCB RVA=unavailable"); }
    }

    [Token(Token = "0x6000FCC")]
    public VolumeChoice(T value, bool @override = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCC token=0x6000FCC RVA=unavailable");
    }

    [Token(Token = "0x6000FCD")]
    internal override VolumeParameter.State CreateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCD token=0x6000FCD RVA=unavailable");
    }

    [Token(Token = "0x6000FCE")]
    internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FCE token=0x6000FCE RVA=unavailable");
    }
}
