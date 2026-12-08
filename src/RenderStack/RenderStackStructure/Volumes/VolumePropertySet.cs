// MIXED GAME SOURCE. Reviewed volume-state and native leaf bodies; remaining members are explicit unknowns.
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001002 token=0x6001002 RVA=0x4B4E400"); }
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001008 token=0x6001008 RVA=0x4B4E4B0"); }
    }

    [Token(Token = "0x1700067C")]
    public bool IsEmpty
    {
        [Token(Token = "0x6001009")]
        [Address(RVA = "0x4B4E500", Offset = "0x4B4CF00", VA = "0x184B4E500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001009 token=0x6001009 RVA=0x4B4E500"); }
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100C token=0x600100C RVA=0x4B4E550");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100D token=0x600100D RVA=0x4B4E9E0");
    }

    [Token(Token = "0x600100E")]
    [Address(RVA = "0x4B4F500", Offset = "0x4B4DF00", VA = "0x184B4F500")]
    public void Bind(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100E token=0x600100E RVA=0x4B4F500");
    }

    [Token(Token = "0x600100F")]
    [Address(RVA = "0x4B4F680", Offset = "0x4B4E080", VA = "0x184B4F680")]
    public bool BaselineChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100F token=0x600100F RVA=0x4B4F680");
    }

    [Token(Token = "0x6001010")]
    [Address(RVA = "0x4B4F800", Offset = "0x4B4E200", VA = "0x184B4F800")]
    public void Blend(NativeList<VolumeBlendQuery.BlendData> blends)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001010 token=0x6001010 RVA=0x4B4F800");
    }

    [Token(Token = "0x6001011")]
    [Address(RVA = "0x4B4FC90", Offset = "0x4B4E690", VA = "0x184B4FC90")]
    public void Evaluate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001011 token=0x6001011 RVA=0x4B4FC90");
    }

    [Token(Token = "0x6001012")]
    [Address(RVA = "0x4B4FF20", Offset = "0x4B4E920", VA = "0x184B4FF20")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001012 token=0x6001012 RVA=0x4B4FF20");
    }

    [Token(Token = "0x6001013")]
    [Address(RVA = "0x4B50080", Offset = "0x4B4EA80", VA = "0x184B50080", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001013 token=0x6001013 RVA=0x4B50080");
    }

    [Token(Token = "0x6001014")]
    [Address(RVA = "0x4B504B0", Offset = "0x4B4EEB0", VA = "0x184B504B0")]
    private void Compile(RenderStackVolume volume, RenderStack renderStack, Dictionary<Type, Type> errors, bool prepareParameters = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001014 token=0x6001014 RVA=0x4B504B0");
    }

    [Token(Token = "0x6001015")]
    [Address(RVA = "0x4B50810", Offset = "0x4B4F210", VA = "0x184B50810")]
    private int GetOrCreateState(RenderStackVolumeProperty property, RenderStack renderStack, Dictionary<Type, Type> errors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001015 token=0x6001015 RVA=0x4B50810");
    }

    [Token(Token = "0x6001016")]
    [Address(RVA = "0x4B50BA0", Offset = "0x4B4F5A0", VA = "0x184B50BA0")]
    private static void Validate(RenderStackVolume volume, RenderStackVolumeProperty property, int index, HashSet<Type> propertyTypes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001016 token=0x6001016 RVA=0x4B50BA0");
    }

    [Token(Token = "0x6001017")]
    [Address(RVA = "0x4B50D80", Offset = "0x4B4F780", VA = "0x184B50D80")]
    public VolumePropertySet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001017 token=0x6001017 RVA=0x4B50D80");
    }
}
