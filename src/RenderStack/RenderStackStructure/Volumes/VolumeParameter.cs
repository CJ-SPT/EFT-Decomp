// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.
// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.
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
            get
            {
                // Reimplemented token=0x06000FF3; native variants in evidence/renderstack-volumes-native.json.
                // Evidence: evidence/renderstack-volumes-recovery.json.
                return Active__BackingField;
            }
            [Token(Token = "0x6000FF4")]
            [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06000FF4; native variants in evidence/renderstack-volumes-native.json.
                // Evidence: evidence/renderstack-volumes-recovery.json.
                Active__BackingField = value;
            }
        }

        [Token(Token = "0x17000675")]
        public virtual float Scale
        {
            [Token(Token = "0x6000FF5")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "4")]
            get
            {
                // Reimplemented token=0x06000FF5; native variants in evidence/renderstack-volumes-native.json.
                // Evidence: evidence/renderstack-volumes-recovery.json.
                return 1f;
            }
        }

        [Token(Token = "0x6000FF6")]
        [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "5")]
        public virtual void Reset()
        {
            // Reimplemented token=0x06000FF6; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            Active = false;
        }

        [Token(Token = "0x6000FF7")]
        [Address(RVA = "0x4B4E3A0", Offset = "0x4B4CDA0", VA = "0x184B4E3A0")]
        internal void Blend(VolumeParameter parameter, float opacity, bool add)
        {
            // Reimplemented token=0x06000FF7; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            if (Active || opacity > 0f)
            {
                Active = true;
            }
            else
            {
                Active = false;
            }
            Accumulate(parameter, opacity, add);
        }

        [Token(Token = "0x6000FF8")]
        protected abstract void Accumulate(VolumeParameter parameter, float opacity, bool add);

        [Token(Token = "0x6000FF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected State()
        {
            // Reimplemented token=0x06000FF9; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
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
        get
        {
            // Reimplemented token=0x06000FE7; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return _override;
        }
        [Token(Token = "0x6000FE8")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        set
        {
            // Reimplemented token=0x06000FE8; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            _override = value;
        }
    }

    [Token(Token = "0x17000671")]
    public RenderStackVolumeOperation Operation
    {
        [Token(Token = "0x6000FE9")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        get
        {
            // Reimplemented token=0x06000FE9; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return _operation;
        }
        [Token(Token = "0x6000FEA")]
        [Address(RVA = "0x4B4E210", Offset = "0x4B4CC10", VA = "0x184B4E210")]
        set
        {
            // Reimplemented token=0x06000FEA; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            if (value == RenderStackVolumeOperation.Add && IsChoice)
            {
                throw new ArgumentException("[rs] Choice parameters support only Set", nameof(value));
            }
            _operation = value;
        }
    }

    [Token(Token = "0x17000672")]
    public virtual bool IsChoice
    {
        [Token(Token = "0x6000FEB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000FEB; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000673")]
    internal int Index
    {
        [Token(Token = "0x6000FEC")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FEC; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return Index__BackingField;
        }
        [Token(Token = "0x6000FED")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000FED; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            Index__BackingField = value;
        }
    }

    [Token(Token = "0x6000FEE")]
    [Address(RVA = "0x4562970", Offset = "0x4561370", VA = "0x184562970")]
    protected VolumeParameter(bool @override, RenderStackVolumeOperation operation)
    {
        // Reimplemented token=0x06000FEE; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        _override = @override;
        _operation = operation;
    }

    [Token(Token = "0x6000FEF")]
    internal abstract State CreateState();

    [Token(Token = "0x6000FF0")]
    [Address(RVA = "0x4B4E2B0", Offset = "0x4B4CCB0", VA = "0x184B4E2B0")]
    internal bool Lerp(VolumeParameter start, VolumeParameter end, float t)
    {
        // Reimplemented token=0x06000FF0; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        bool previousOverride = _override;
        RenderStackVolumeOperation previousOperation = _operation;
        VolumeParameter selected = t < 0.5f ? start : end;
        if (selected != null && selected._override)
        {
            _override = true;
        }
        else
        {
            _override = false;
        }
        if (_override)
        {
            _operation = selected._operation;
            if (Overrides(start, _operation) && Overrides(end, _operation))
            {
                LerpInternal(start, end, t);
            }
            else
            {
                LerpInternal(selected, selected, 0f);
            }
        }
        return _override != previousOverride || _operation != previousOperation;
    }

    [Token(Token = "0x6000FF1")]
    internal abstract void LerpInternal(VolumeParameter start, VolumeParameter end, float t);

    [Token(Token = "0x6000FF2")]
    [Address(RVA = "0x4B4E380", Offset = "0x4B4CD80", VA = "0x184B4E380")]
    private static bool Overrides(VolumeParameter parameter, RenderStackVolumeOperation operation)
    {
        // Reimplemented token=0x06000FF2; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return parameter != null && parameter._override && parameter._operation == operation;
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
            // Reimplemented token=0x06000FFF; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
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
        get
        {
            // Reimplemented token=0x06000FFA; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            return _value;
        }
        [Token(Token = "0x6000FFB")]
        set
        {
            // Reimplemented token=0x06000FFB; native variants in evidence/renderstack-volumes-native.json.
            // Evidence: evidence/renderstack-volumes-recovery.json.
            _value = value;
        }
    }

    [Token(Token = "0x6000FFC")]
    protected VolumeParameter(T value, bool @override, RenderStackVolumeOperation operation)
        : base(@override, operation)
    {
        // Reimplemented token=0x06000FFC; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        _value = value;
    }

    [Token(Token = "0x6000FFD")]
    internal T Resolve(VolumePropertyState state, T baseline)
    {
        // Reimplemented token=0x06000FFD; native variants in evidence/renderstack-volumes-native.json.
        // Evidence: evidence/renderstack-volumes-recovery.json.
        return ((State)state[this]).Resolve(baseline);
    }
}
