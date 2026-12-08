// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-choice-time-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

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
                // Reimplemented token=0x06001068; native variants in evidence/renderstack-choice-time-native.json.
                // Evidence: evidence/renderstack-choice-time-recovery.json.
                Value = value;
                Opacity = opacity;
                Add = add;
            }
        }

        [Token(Token = "0x4001012")]
        [FieldOffset(Offset = "0x18")]
        private readonly List<Step> _steps;

        [Token(Token = "0x6001064")]
        [Address(RVA = "0x4B559B0", Offset = "0x4B543B0", VA = "0x184B559B0", Slot = "5")]
        public override void Reset()
        {
            // Reimplemented token=0x06001064; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            base.Reset();
            _steps.Clear();
        }

        [Token(Token = "0x6001065")]
        [Address(RVA = "0x4B55A00", Offset = "0x4B54400", VA = "0x184B55A00", Slot = "6")]
        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            // Reimplemented token=0x06001065; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            _steps.Add(new Step(((VolumeTime)parameter).Value, opacity, add));
        }

        [Token(Token = "0x6001066")]
        [Address(RVA = "0x4B55B60", Offset = "0x4B54560", VA = "0x184B55B60", Slot = "7")]
        public override float Resolve(float baseline)
        {
            // Reimplemented token=0x06001066; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            foreach (Step step in _steps)
            {
                if (step.Add)
                {
                    baseline += step.Value * step.Opacity;
                }
                else
                {
                    baseline += Mathf.DeltaAngle(baseline * 15f, step.Value * 15f) / 15f * step.Opacity;
                }
            }
            return baseline;
        }

        [Token(Token = "0x6001067")]
        [Address(RVA = "0x4B55D40", Offset = "0x4B54740", VA = "0x184B55D40")]
        public TimeState()
        {
            // Reimplemented token=0x06001067; native variants in evidence/renderstack-choice-time-native.json.
            // Evidence: evidence/renderstack-choice-time-recovery.json.
            _steps = new List<Step>();
        }
    }

    [Token(Token = "0x6001061")]
    [Address(RVA = "0x4B556D0", Offset = "0x4B540D0", VA = "0x184B556D0")]
    public VolumeTime(float value, bool @override = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
        : base(value, @override, operation)
    {
        // Reimplemented token=0x06001061; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
    }

    [Token(Token = "0x6001062")]
    [Address(RVA = "0x4B55740", Offset = "0x4B54140", VA = "0x184B55740", Slot = "5")]
    internal override VolumeParameter.State CreateState()
    {
        // Reimplemented token=0x06001062; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
        return new TimeState();
    }

    [Token(Token = "0x6001063")]
    [Address(RVA = "0x4B55830", Offset = "0x4B54230", VA = "0x184B55830", Slot = "6")]
    internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
    {
        // Reimplemented token=0x06001063; native variants in evidence/renderstack-choice-time-native.json.
        // Evidence: evidence/renderstack-choice-time-recovery.json.
        float from = ((VolumeTime)start).Value;
        float to = ((VolumeTime)end).Value;
        if (Operation == RenderStackVolumeOperation.Add)
        {
            Value = from + (to - from) * t;
        }
        else
        {
            Value = Mathf.Repeat(from + Mathf.DeltaAngle(from * 15f, to * 15f) / 15f * t, 24f);
        }
    }
}
