// Reviewed volume property compilation, blending, lifecycle and original declarations.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using Unity.Collections;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x200024B")]
internal sealed class VolumePropertySet : IDisposable
{
    [Token(Token = "0x200024C")]
    private sealed class StateEntry
    {
        [Token(Token = "0x4000FD2")]
        [FieldOffset(Offset = "0x10")]
        public readonly VolumePropertyState State;

        [Token(Token = "0x4000FD3")]
        [FieldOffset(Offset = "0x18")]
        public uint LocalMask;

        [Token(Token = "0x4000FD4")]
        [FieldOffset(Offset = "0x1C")]
        public uint Mask;

        [Token(Token = "0x6001018")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public StateEntry(VolumePropertyState state)
        {
            // Reimplemented token=0x06001018 nativeRVA=0x700780.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            State = state;
        }
    }

    [Token(Token = "0x200024D")]
    public readonly struct Range
    {
        [Token(Token = "0x4000FD5")]
        [FieldOffset(Offset = "0x0")]
        public readonly int Start;

        [Token(Token = "0x4000FD6")]
        [FieldOffset(Offset = "0x4")]
        public readonly int Count;

        [Token(Token = "0x6001019")]
        [Address(RVA = "0x6C2020", Offset = "0x6C0A20", VA = "0x1806C2020")]
        public Range(int start, int count)
        {
            // Reimplemented token=0x06001019 nativeRVA=0x6C2020.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            Start = start;
            Count = count;
        }
    }

    [Token(Token = "0x200024E")]
    public readonly struct PlayerRange
    {
        [Token(Token = "0x4000FD7")]
        [FieldOffset(Offset = "0x0")]
        public readonly RenderStackPlayerVolume Volume;

        [Token(Token = "0x4000FD8")]
        [FieldOffset(Offset = "0x8")]
        public readonly Range Range;

        [Token(Token = "0x600101A")]
        [Address(RVA = "0x3201AA0", Offset = "0x32004A0", VA = "0x183201AA0")]
        public PlayerRange(RenderStackPlayerVolume volume, Range range)
        {
            // Reimplemented token=0x0600101A nativeRVA=0x3201AA0.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            Volume = volume;
            Range = range;
        }
    }

    [Token(Token = "0x200024F")]
    public struct PropertyData
    {
        [Token(Token = "0x4000FD9")]
        [FieldOffset(Offset = "0x0")]
        public int StateIndex;

        [Token(Token = "0x4000FDA")]
        [FieldOffset(Offset = "0x4")]
        public uint SetMask;

        [Token(Token = "0x4000FDB")]
        [FieldOffset(Offset = "0x8")]
        public uint AddMask;

        [Token(Token = "0x4000FDC")]
        [FieldOffset(Offset = "0xC")]
        public uint DiscreteMask;
    }

    [Token(Token = "0x4000FC5")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<StateEntry> _states;

    [Token(Token = "0x4000FC6")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<VolumePropertyState> _activeStates;

    [Token(Token = "0x4000FC7")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<Type, int> _stateIndices;

    [Token(Token = "0x4000FC8")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, Type> _missingDependencies;

    [Token(Token = "0x4000FC9")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<Type, Type> _localErrors;

    [Token(Token = "0x4000FCA")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<Type> _propertyTypes;

    [Token(Token = "0x4000FCB")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<RenderStackVolumeProperty> _properties;

    [Token(Token = "0x4000FCC")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<PlayerRange> _players;

    [Token(Token = "0x4000FCD")]
    [FieldOffset(Offset = "0x50")]
    private NativeList<PropertyData> _data;

    [Token(Token = "0x4000FCE")]
    [FieldOffset(Offset = "0x58")]
    private int _localPropertyCount;

    [Token(Token = "0x4000FCF")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Range[] Ranges__BackingField;

    [Token(Token = "0x4000FD0")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Range GlobalRange__BackingField;

    [Token(Token = "0x4000FD1")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private int FieldCount__BackingField;

    [Token(Token = "0x17000677")]
    public NativeArray<PropertyData> Data
    {
        [Token(Token = "0x6001002")]
        [Address(RVA = "0x4B4E400", Offset = "0x4B4CE00", VA = "0x184B4E400")]
        get
        {
            // Reimplemented token=0x06001002 nativeRVA=0x4B4E400.
            // Evidence: evidence/renderstack-property-set-recovery.json.
            return _data.AsArray();
        }
    }

    [Token(Token = "0x17000678")]
    public Range[] Ranges
    {
        [Token(Token = "0x6001003")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001003 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Ranges__BackingField;
        }
        [Token(Token = "0x6001004")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001004 nativeRVA=0x7227D0.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            Ranges__BackingField = value;
        }
    }

    [Token(Token = "0x17000679")]
    public Range GlobalRange
    {
        [Token(Token = "0x6001005")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001005 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            return GlobalRange__BackingField;
        }
        [Token(Token = "0x6001006")]
        [Address(RVA = "0xF03D70", Offset = "0xF02770", VA = "0x180F03D70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001006 nativeRVA=0xF03D70.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            GlobalRange__BackingField = value;
        }
    }

    [Token(Token = "0x1700067A")]
    public IReadOnlyList<PlayerRange> Players
    {
        [Token(Token = "0x6001007")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06001007 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-volume-state-recovery.json.
            return _players;
        }
    }

    [Token(Token = "0x1700067B")]
    public int StateCount
    {
        [Token(Token = "0x6001008")]
        [Address(RVA = "0x4B4E4B0", Offset = "0x4B4CEB0", VA = "0x184B4E4B0")]
        get
        {
            // Reimplemented token=0x06001008 nativeRVA=0x4B4E4B0.
            // Evidence: evidence/renderstack-property-set-recovery.json.
            return _states.Count;
        }
    }

    [Token(Token = "0x1700067C")]
    public bool IsEmpty
    {
        [Token(Token = "0x6001009")]
        [Address(RVA = "0x4B4E500", Offset = "0x4B4CF00", VA = "0x184B4E500")]
        get
        {
            // Reimplemented token=0x06001009 nativeRVA=0x4B4E500.
            // Evidence: evidence/renderstack-property-set-recovery.json.
            return _activeStates.Count == 0;
        }
    }

    [Token(Token = "0x1700067D")]
    public int FieldCount
    {
        [Token(Token = "0x600100A")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600100A nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.FieldCount__BackingField;
        }
        [Token(Token = "0x600100B")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600100B nativeRVA=0xFCDD50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.FieldCount__BackingField = value;
        }
    }

    [Token(Token = "0x600100C")]
    [Address(RVA = "0x4B4E550", Offset = "0x4B4CF50", VA = "0x184B4E550")]
    public void Build(IReadOnlyList<RenderStackVolume> volumes, RenderStack renderStack)
    {
        // Reimplemented token=0x0600100C nativeRVA=0x4B4E550.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        _data = new NativeList<PropertyData>(Allocator.Persistent);
        Ranges = new Range[volumes.Count];
        for (int i = 0; i < volumes.Count; i++)
        {
            int start = _data.Length;
            if (volumes[i].IsLocal)
            {
                Compile(volumes[i], renderStack, _localErrors, prepareParameters: true);
            }
            Ranges[i] = new Range(start, _data.Length - start);
        }
        _localPropertyCount = _data.Length;
        foreach (StateEntry entry in _states)
        {
            entry.LocalMask = entry.Mask;
        }
    }

    [Token(Token = "0x600100D")]
    [Address(RVA = "0x4B4E9E0", Offset = "0x4B4D3E0", VA = "0x184B4E9E0")]
    public void SetVolumes(
        RenderStackVolume global,
        IReadOnlyList<RenderStackPlayerVolume> players,
        RenderStack renderStack,
        Dictionary<Type, Type> errors
    )
    {
        // Reimplemented token=0x0600100D nativeRVA=0x4B4E9E0.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        _data.ResizeUninitialized(_localPropertyCount);
        _properties.RemoveRange(_localPropertyCount, _properties.Count - _localPropertyCount);
        foreach (StateEntry entry in _states)
        {
            entry.Mask = entry.LocalMask;
        }
        errors.Clear();
        foreach (KeyValuePair<Type, Type> error in _localErrors)
        {
            errors.Add(error.Key, error.Value);
        }
        int globalStart = _data.Length;
        if (global)
        {
            Compile(global, renderStack, errors);
        }
        GlobalRange = new Range(globalStart, _data.Length - globalStart);
        _players.Clear();
        for (int i = 0; i < players.Count; i++)
        {
            RenderStackPlayerVolume player = players[i];
            int start = _data.Length;
            Compile(player, renderStack, errors);
            _players.Add(new PlayerRange(player, new Range(start, _data.Length - start)));
        }
        _activeStates.Clear();
        FieldCount = 0;
        foreach (StateEntry entry in _states)
        {
            entry.State.Enabled = entry.Mask != 0;
            if (entry.State.Enabled)
            {
                _activeStates.Add(entry.State);
                uint bits = entry.Mask;
                while (bits != 0)
                {
                    FieldCount++;
                    bits &= bits - 1;
                }
            }
        }
    }

    [Token(Token = "0x600100E")]
    [Address(RVA = "0x4B4F500", Offset = "0x4B4DF00", VA = "0x184B4F500")]
    public void Bind(RenderStack renderStack)
    {
        // Reimplemented token=0x0600100E nativeRVA=0x4B4F500.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        foreach (StateEntry entry in _states)
        {
            entry.State.Bind(renderStack);
        }
    }

    [Token(Token = "0x600100F")]
    [Address(RVA = "0x4B4F680", Offset = "0x4B4E080", VA = "0x184B4F680")]
    public bool BaselineChanged()
    {
        // Reimplemented token=0x0600100F nativeRVA=0x4B4F680.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        bool changed = false;
        foreach (VolumePropertyState state in _activeStates)
        {
            changed |= state.BaselineChanged();
        }
        return changed;
    }

    [Token(Token = "0x6001010")]
    [Address(RVA = "0x4B4F800", Offset = "0x4B4E200", VA = "0x184B4F800")]
    public void Blend(NativeList<VolumeBlendQuery.BlendData> blends)
    {
        // Reimplemented token=0x06001010 nativeRVA=0x4B4F800.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        foreach (VolumePropertyState state in _activeStates)
        {
            state.Reset();
        }
        for (int i = blends.Length - 1; i >= 0; i--)
        {
            VolumeBlendQuery.BlendData blend = blends[i];
            _states[blend.StateIndex].State.Blend(_properties[blend.PropertyIndex], blend.SetMask, blend.AddMask, blend.Opacity);
        }
        Evaluate();
    }

    [Token(Token = "0x6001011")]
    [Address(RVA = "0x4B4FC90", Offset = "0x4B4E690", VA = "0x184B4FC90")]
    public void Evaluate()
    {
        // Reimplemented token=0x06001011 nativeRVA=0x4B4FC90.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        foreach (VolumePropertyState state in _activeStates)
        {
            state.Stage();
        }
        foreach (VolumePropertyState state in _activeStates)
        {
            state.Evaluate();
        }
    }

    [Token(Token = "0x6001012")]
    [Address(RVA = "0x4B4FF20", Offset = "0x4B4E920", VA = "0x184B4FF20")]
    public void Apply()
    {
        // Reimplemented token=0x06001012 nativeRVA=0x4B4FF20.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        foreach (VolumePropertyState state in _activeStates)
        {
            state.Apply();
        }
    }

    [Token(Token = "0x6001013")]
    [Address(RVA = "0x4B50080", Offset = "0x4B4EA80", VA = "0x184B50080", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001013 nativeRVA=0x4B50080.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        foreach (StateEntry entry in _states)
        {
            entry.State.Dispose();
        }
        _states.Clear();
        _activeStates.Clear();
        _stateIndices.Clear();
        _missingDependencies.Clear();
        _localErrors.Clear();
        _propertyTypes.Clear();
        if (_data.IsCreated)
        {
            _data.Dispose();
        }
        _data = default;
        _properties.Clear();
        _players.Clear();
        Ranges = Array.Empty<Range>();
        FieldCount = 0;
    }

    [Token(Token = "0x6001014")]
    [Address(RVA = "0x4B504B0", Offset = "0x4B4EEB0", VA = "0x184B504B0")]
    private void Compile(RenderStackVolume volume, RenderStack renderStack, Dictionary<Type, Type> errors, bool prepareParameters = false)
    {
        // Reimplemented token=0x06001014 nativeRVA=0x4B504B0.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        _propertyTypes.Clear();
        IReadOnlyList<RenderStackVolumeProperty> properties = volume.Properties;
        for (int i = 0; i < properties.Count; i++)
        {
            RenderStackVolumeProperty property = properties[i];
            Validate(volume, property, i, _propertyTypes);
            if (prepareParameters)
            {
                property.PrepareParameters();
            }
            VolumePropertyMask mask = property.Fields;
            if (mask.Override != 0)
            {
                int stateIndex = GetOrCreateState(property, renderStack, errors);
                if (stateIndex >= 0)
                {
                    _data.Add(
                        new PropertyData
                        {
                            StateIndex = stateIndex,
                            SetMask = mask.Override & ~mask.Add,
                            AddMask = mask.Add,
                            DiscreteMask = mask.Discrete,
                        }
                    );
                    _properties.Add(property);
                    _states[stateIndex].Mask |= mask.Override;
                }
            }
        }
    }

    [Token(Token = "0x6001015")]
    [Address(RVA = "0x4B50810", Offset = "0x4B4F210", VA = "0x184B50810")]
    private int GetOrCreateState(RenderStackVolumeProperty property, RenderStack renderStack, Dictionary<Type, Type> errors)
    {
        // Reimplemented token=0x06001015 nativeRVA=0x4B50810.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        Type type = property.GetType();
        if (_stateIndices.TryGetValue(type, out int index))
        {
            if (index < 0)
            {
                errors[type] = _missingDependencies[type];
            }
            return index;
        }
        index = _states.Count;
        try
        {
            VolumePropertyState state = property.Bind(renderStack);
            _states.Add(new StateEntry(state));
        }
        catch (RenderStackVolumeProperty.MissingDependencyException error)
        {
            index = -1;
            _missingDependencies.Add(type, error.RequiredType);
            errors[type] = error.RequiredType;
        }
        _stateIndices.Add(type, index);
        return index;
    }

    [Token(Token = "0x6001016")]
    [Address(RVA = "0x4B50BA0", Offset = "0x4B4F5A0", VA = "0x184B50BA0")]
    private static void Validate(RenderStackVolume volume, RenderStackVolumeProperty property, int index, HashSet<Type> propertyTypes)
    {
        // Reimplemented token=0x06001016 nativeRVA=0x4B50BA0.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        if (property == null)
        {
            throw new InvalidOperationException(string.Format("Volume {0} contains a missing property at index {1}", volume.name, index));
        }
        Type type = property.GetType();
        if (!propertyTypes.Add(type))
        {
            throw new InvalidOperationException("Volume " + volume.name + " contains more than one " + type.Name);
        }
    }

    [Token(Token = "0x6001017")]
    [Address(RVA = "0x4B50D80", Offset = "0x4B4F780", VA = "0x184B50D80")]
    public VolumePropertySet()
    {
        // Reimplemented token=0x06001017 nativeRVA=0x4B50D80.
        // Evidence: evidence/renderstack-property-set-recovery.json.
        _states = new List<StateEntry>();
        _activeStates = new List<VolumePropertyState>();
        _stateIndices = new Dictionary<Type, int>();
        _missingDependencies = new Dictionary<Type, Type>();
        _localErrors = new Dictionary<Type, Type>();
        _propertyTypes = new HashSet<Type>();
        _properties = new List<RenderStackVolumeProperty>();
        _players = new List<PlayerRange>();
        Ranges = Array.Empty<Range>();
    }
}
