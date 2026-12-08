// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-choice-time-recovery.json for provenance and verification limits.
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
            get
            {
                // Reimplemented token=0x06000FCF; native variants in evidence/renderstack-choice-time-native.json.
                // Evidence: evidence/renderstack-choice-time-recovery.json.
                return Value__BackingField;
            }
            [Token(Token = "0x6000FD0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06000FD0; native variants in evidence/renderstack-choice-time-native.json.
                // Evidence: evidence/renderstack-choice-time-recovery.json.
                Value__BackingField = value;
            }
        }

        [Token(Token = "0x1700066E")]
        public bool Selected
        {
            [Token(Token = "0x6000FD1")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000FD1; native variants in evidence/renderstack-choice-time-native.json.
                // Evidence: evidence/renderstack-choice-time-recovery.json.
                return Selected__BackingField;
            }
            [Token(Token = "0x6000FD2")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06000FD2; native variants in evidence/renderstack-choice-time-native.json.
                // Evidence: evidence/renderstack-choice-time-recovery.json.
                Selected__BackingField = value;
            }
        }

        [Token(Token = "0x6000FD3")]
        public override void Reset()
        {
            // Reimplemented token=0x06000FD3; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            base.Reset();
            Value = default;
            Selected = false;
        }

        [Token(Token = "0x6000FD4")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            // Reimplemented token=0x06000FD4; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            Value = ((VolumeChoice<T>)parameter).Value;
            Selected = true;
        }

        [Token(Token = "0x6000FD5")]
        public override T Resolve(T baseline)
        {
            // Reimplemented token=0x06000FD5; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            return Selected ? Value : baseline;
        }

        [Token(Token = "0x6000FD6")]
        public ChoiceState()
        {
            // Reimplemented token=0x06000FD6; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
        }
    }

    [Token(Token = "0x1700066C")]
    public override bool IsChoice
    {
        [Token(Token = "0x6000FCB")]
        get
        {
            // Reimplemented token=0x06000FCB; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6000FCC")]
    public VolumeChoice(T value, bool @override = false)
        : base(value, @override, RenderStackVolumeOperation.Set)
    {
        // Reimplemented token=0x06000FCC; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
    }

    [Token(Token = "0x6000FCD")]
    internal override VolumeParameter.State CreateState()
    {
        // Reimplemented token=0x06000FCD; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
        return new ChoiceState();
    }

    [Token(Token = "0x6000FCE")]
    internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        // Reimplemented token=0x06000FCE; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
        Value = ((VolumeChoice<T>)(t < 0.5f ? start : end)).Value;
    }
}
