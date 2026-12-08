// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000244")]
public abstract class VolumeLinearParameter<T> : VolumeParameter<T>
{
    [Token(Token = "0x2000245")]
    private sealed class LinearState : State
    {
        [Token(Token = "0x4000FBA")]
        [FieldOffset(Offset = "0x0")]
        private readonly VolumeLinearParameter<T> _parameter;

        [Token(Token = "0x4000FBB")]
        [FieldOffset(Offset = "0x0")]
        private float _scale;

        [Token(Token = "0x4000FBC")]
        [FieldOffset(Offset = "0x0")]
        private Vector4 _offset;

        [Token(Token = "0x1700066F")]
        public override float Scale
        {
            [Token(Token = "0x6000FE2")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE2 token=0x6000FE2 RVA=unavailable"); }
        }

        [Token(Token = "0x6000FE3")]
        public LinearState(VolumeLinearParameter<T> parameter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE3 token=0x6000FE3 RVA=unavailable");
        }

        [Token(Token = "0x6000FE4")]
        public override void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE4 token=0x6000FE4 RVA=unavailable");
        }

        [Token(Token = "0x6000FE5")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE5 token=0x6000FE5 RVA=unavailable");
        }

        [Token(Token = "0x6000FE6")]
        public override T Resolve(T baseline)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FE6 token=0x6000FE6 RVA=unavailable");
        }
    }

    [Token(Token = "0x6000FDD")]
    protected VolumeLinearParameter(T value, bool @override, RenderStackVolumeOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDD token=0x6000FDD RVA=unavailable");
    }

    [Token(Token = "0x6000FDE")]
    internal sealed override VolumeParameter.State CreateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDE token=0x6000FDE RVA=unavailable");
    }

    [Token(Token = "0x6000FDF")]
    internal sealed override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FDF token=0x6000FDF RVA=unavailable");
    }

    [Token(Token = "0x6000FE0")]
    protected abstract Vector4 Pack(T value);

    [Token(Token = "0x6000FE1")]
    protected abstract T Unpack(Vector4 value);
}
