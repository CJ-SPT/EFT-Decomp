// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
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
            get
            {
                // Reimplemented token=0x06000FE2; native variants in evidence/renderstack-volumes-native.json.
                // Evidence: evidence/renderstack-volumes-recovery.json.
                return _scale;
            }
        }

        [Token(Token = "0x6000FE3")]
        public LinearState(VolumeLinearParameter<T> parameter)
        {
            // Reimplemented token=0x06000FE3; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            _scale = 1f;
            _parameter = parameter;
        }

        [Token(Token = "0x6000FE4")]
        public override void Reset()
        {
            // Reimplemented token=0x06000FE4; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            base.Reset();
            _scale = 1f;
            _offset = default;
        }

        [Token(Token = "0x6000FE5")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            // Reimplemented token=0x06000FE5; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            Vector4 value = _parameter.Pack(((VolumeParameter<T>)parameter).Value);
            if (add)
            {
                _offset = value * opacity + _offset;
            }
            else
            {
                float remaining = 1f - opacity;
                _scale = remaining * _scale;
                _offset = value * opacity + _offset * remaining;
            }
        }

        [Token(Token = "0x6000FE6")]
        public override T Resolve(T baseline)
        {
            // Reimplemented token=0x06000FE6; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return _parameter.Unpack(_parameter.Pack(baseline) * _scale + _offset);
        }
    }

    [Token(Token = "0x6000FDD")]
    protected VolumeLinearParameter(T value, bool @override, RenderStackVolumeOperation operation)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x06000FDD; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
    }

    [Token(Token = "0x6000FDE")]
    internal sealed override VolumeParameter.State CreateState()
    {
        // Reimplemented token=0x06000FDE; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return new LinearState(this);
    }

    [Token(Token = "0x6000FDF")]
    internal sealed override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        // Reimplemented token=0x06000FDF; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        Vector4 from = Pack(((VolumeParameter<T>)start).Value);
        Vector4 to = Pack(((VolumeParameter<T>)end).Value);
        Value = Unpack(Vector4.LerpUnclamped(from, to, t));
    }

    [Token(Token = "0x6000FE0")]
    protected abstract Vector4 Pack(T value);

    [Token(Token = "0x6000FE1")]
    protected abstract T Unpack(Vector4 value);
}
