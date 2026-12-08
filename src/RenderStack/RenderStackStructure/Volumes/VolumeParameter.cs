// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Animations;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000246")]
public abstract class VolumeParameter
{
    [Token(Token = "0x2000247")]
    internal abstract class State
    {
        [Token(Token = "0x4000FC0")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private bool Active__BackingField;

        [Token(Token = "0x17000674")]
        public bool Active
        {
            [Token(Token = "0x6000FF3")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF3 token=0x6000FF3 RVA=0x805030"); }
            [Token(Token = "0x6000FF4")]
            [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF4 token=0x6000FF4 RVA=0x805040"); }
        }

        [Token(Token = "0x17000675")]
        public virtual float Scale
        {
            [Token(Token = "0x6000FF5")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF5 token=0x6000FF5 RVA=0x6C37D0"); }
        }

        [Token(Token = "0x6000FF6")]
        [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "5")]
        public virtual void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF6 token=0x6000FF6 RVA=0xF0B7E0");
        }

        [Token(Token = "0x6000FF7")]
        [Address(RVA = "0x4B4E3A0", Offset = "0x4B4CDA0", VA = "0x184B4E3A0")]
        internal void Blend(VolumeParameter parameter, float opacity, bool add)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF7 token=0x6000FF7 RVA=0x4B4E3A0");
        }

        [Token(Token = "0x6000FF8")]
        protected abstract void Accumulate(VolumeParameter parameter, float opacity, bool add);

        [Token(Token = "0x6000FF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected State()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF9 token=0x6000FF9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4000FBD")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    [NotKeyable]
    private bool _override;

    [Token(Token = "0x4000FBE")]
    [FieldOffset(Offset = "0x11")]
    [SerializeField]
    [NotKeyable]
    private RenderStackVolumeOperation _operation;

    [Token(Token = "0x4000FBF")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int Index__BackingField;

    [Token(Token = "0x17000670")]
    public bool Override
    {
        [Token(Token = "0x6000FE7")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE7 token=0x6000FE7 RVA=0x805030"); }
        [Token(Token = "0x6000FE8")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE8 token=0x6000FE8 RVA=0x805040"); }
    }

    [Token(Token = "0x17000671")]
    public RenderStackVolumeOperation Operation
    {
        [Token(Token = "0x6000FE9")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE9 token=0x6000FE9 RVA=0xDBB600"); }
        [Token(Token = "0x6000FEA")]
        [Address(RVA = "0x4B4E210", Offset = "0x4B4CC10", VA = "0x184B4E210")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEA token=0x6000FEA RVA=0x4B4E210"); }
    }

    [Token(Token = "0x17000672")]
    public virtual bool IsChoice
    {
        [Token(Token = "0x6000FEB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEB token=0x6000FEB RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000673")]
    internal int Index
    {
        [Token(Token = "0x6000FEC")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEC token=0x6000FEC RVA=0x871A20"); }
        [Token(Token = "0x6000FED")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FED token=0x6000FED RVA=0x871A30"); }
    }

    [Token(Token = "0x6000FEE")]
    [Address(RVA = "0x4562970", Offset = "0x4561370", VA = "0x184562970")]
    protected VolumeParameter(bool @override, RenderStackVolumeOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FEE token=0x6000FEE RVA=0x4562970");
    }

    [Token(Token = "0x6000FEF")]
    internal abstract State CreateState();

    [Token(Token = "0x6000FF0")]
    [Address(RVA = "0x4B4E2B0", Offset = "0x4B4CCB0", VA = "0x184B4E2B0")]
    internal bool Lerp(VolumeParameter start, VolumeParameter end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF0 token=0x6000FF0 RVA=0x4B4E2B0");
    }

    [Token(Token = "0x6000FF1")]
    internal abstract void LerpInternal(VolumeParameter start, VolumeParameter end, float t);

    [Token(Token = "0x6000FF2")]
    [Address(RVA = "0x4B4E380", Offset = "0x4B4CD80", VA = "0x184B4E380")]
    private static bool Overrides(VolumeParameter parameter, RenderStackVolumeOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF2 token=0x6000FF2 RVA=0x4B4E380");
    }
}

[Serializable]
[Token(Token = "0x2000248")]
public abstract class VolumeParameter<T> : VolumeParameter
{
    [Token(Token = "0x2000249")]
    internal new abstract class State : VolumeParameter.State
    {
        [Token(Token = "0x6000FFE")]
        public abstract T Resolve(T baseline);

        [Token(Token = "0x6000FFF")]
        protected State()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFF token=0x6000FFF RVA=unavailable");
        }
    }

    [Token(Token = "0x4000FC1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private T _value;

    [Token(Token = "0x17000676")]
    public T Value
    {
        [Token(Token = "0x6000FFA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFA token=0x6000FFA RVA=unavailable"); }
        [Token(Token = "0x6000FFB")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFB token=0x6000FFB RVA=unavailable"); }
    }

    [Token(Token = "0x6000FFC")]
    protected VolumeParameter(T value, bool @override, RenderStackVolumeOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFC token=0x6000FFC RVA=unavailable");
    }

    [Token(Token = "0x6000FFD")]
    internal T Resolve(VolumePropertyState state, T baseline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFD token=0x6000FFD RVA=unavailable");
    }
}
