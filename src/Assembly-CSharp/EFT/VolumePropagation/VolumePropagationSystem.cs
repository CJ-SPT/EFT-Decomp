// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.VolumePropagation.Rendering;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200277F")]
public sealed class VolumePropagationSystem : IVolumePropagationSystem, IDisposable
{
    [Serializable]
    [Token(Token = "0x2002780")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DDA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DDA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Comparison<IVolumeRenderer> _003C_003E9__40_0;

        [Token(Token = "0x600F734")]
        [Address(RVA = "0xE3B220", Offset = "0xE39C20", VA = "0x180E3B220")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F734 token=0x600F734 RVA=0xE3B220");
        }

        [Token(Token = "0x600F735")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F735 token=0x600F735 RVA=0x6C2000");
        }

        [Token(Token = "0x600F736")]
        [Address(RVA = "0xE3B2C0", Offset = "0xE39CC0", VA = "0x180E3B2C0")]
        internal int _003CTickRenderers_003Eb__40_0(IVolumeRenderer r1, IVolumeRenderer r2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F736 token=0x600F736 RVA=0xE3B2C0");
        }

        [Token(Token = "0x600F737")]
        [Address(RVA = "0xE3B3C0", Offset = "0xE39DC0", VA = "0x180E3B3C0")]
        internal int _003C_002Ecctor_003Eb__55_0(VolumePropagationSource a, VolumePropagationSource b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F737 token=0x600F737 RVA=0xE3B3C0");
        }
    }

    [Token(Token = "0x400DD91")]
    public const int DEFAULT_FRAME_BUDGET = 256;

    [Token(Token = "0x400DD92")]
    public const float MAX_ALLOWED_RADIUS = 8f;

    [Token(Token = "0x400DD93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Comparison<VolumePropagationSource> ByLifetime;

    [Token(Token = "0x400DD94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly VolumeCollisionHandler _collisionHandler;

    [Token(Token = "0x400DD95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly PlayerCollisionProbe _playerProbe;

    [Token(Token = "0x400DD96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, VolumePropagationSource> _activeSources;

    [Token(Token = "0x400DD97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<VolumePropagationSource> _pendingSources;

    [Token(Token = "0x400DD98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly HashSet<int> _expiredBuffer;

    [Token(Token = "0x400DD99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<VolumePropagationSource> _workingBuffer;

    [Token(Token = "0x400DD9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly List<IPlayer> _collisionTickBuffer;

    [Token(Token = "0x400DD9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly IVolumeNetSink _netSink;

    [Token(Token = "0x400DD9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _nextSourceId;

    [Token(Token = "0x400DD9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<int, IVolumeRenderer> _renderers;

    [Token(Token = "0x400DD9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Dictionary<int, IVolumeRenderSettings> _renderSettings;

    [Token(Token = "0x400DD9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Dictionary<int, int> _renderUploadedCount;

    [Token(Token = "0x400DDA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly List<int> _renderersToRemove;

    [Token(Token = "0x400DDA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private int MaxFrameBudget__BackingField;

    [Token(Token = "0x400DDA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<int, IReadOnlyList<IPlayer>> m_OnCollisionTick;

    [Token(Token = "0x400DDA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<int> m_OnSourceExpired;

    [Token(Token = "0x170023FD")]
    public int MaxFrameBudget
    {
        [Token(Token = "0x600F712")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F712 nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxFrameBudget__BackingField;
        }
        [Token(Token = "0x600F713")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F713 nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxFrameBudget__BackingField = value;
        }
    }

    [Token(Token = "0x170023FE")]
    public int ActiveSourceCount
    {
        [Token(Token = "0x600F714")]
        [Address(RVA = "0xE36C80", Offset = "0xE35680", VA = "0x180E36C80", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F714 token=0x600F714 RVA=0xE36C80"); }
    }

    [Token(Token = "0x170023FF")]
    public IEnumerable<IVolumePropagationSourceReadOnly> ActiveSources
    {
        [Token(Token = "0x600F715")]
        [Address(RVA = "0xE36CD0", Offset = "0xE356D0", VA = "0x180E36CD0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F715 token=0x600F715 RVA=0xE36CD0"); }
    }

    [Token(Token = "0x140002E4")]
    public event Action<int, IReadOnlyList<IPlayer>> OnCollisionTick
    {
        [Token(Token = "0x600F716")]
        [Address(RVA = "0xE36D20", Offset = "0xE35720", VA = "0x180E36D20", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F716 token=0x600F716 RVA=0xE36D20"); }
        [Token(Token = "0x600F717")]
        [Address(RVA = "0xE36E40", Offset = "0xE35840", VA = "0x180E36E40", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F717 token=0x600F717 RVA=0xE36E40"); }
    }

    [Token(Token = "0x140002E5")]
    public event Action<int> OnSourceExpired
    {
        [Token(Token = "0x600F718")]
        [Address(RVA = "0xE36F60", Offset = "0xE35960", VA = "0x180E36F60", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F718 token=0x600F718 RVA=0xE36F60"); }
        [Token(Token = "0x600F719")]
        [Address(RVA = "0xE37080", Offset = "0xE35A80", VA = "0x180E37080", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F719 token=0x600F719 RVA=0xE37080"); }
    }

    [Token(Token = "0x600F71A")]
    [Address(RVA = "0xE371A0", Offset = "0xE35BA0", VA = "0x180E371A0")]
    public VolumePropagationSystem([Optional] IVolumeNetSink netSink)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71A token=0x600F71A RVA=0xE371A0");
    }

    [Token(Token = "0x600F71B")]
    [Address(RVA = "0xE377E0", Offset = "0xE361E0", VA = "0x180E377E0", Slot = "11")]
    public int RegisterSource(IVolumeSourceSettings sourceSettings, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71B token=0x600F71B RVA=0xE377E0");
    }

    [Token(Token = "0x600F71C")]
    [Address(RVA = "0xE37E40", Offset = "0xE36840", VA = "0x180E37E40", Slot = "13")]
    public void FreezeSource(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71C token=0x600F71C RVA=0xE37E40");
    }

    [Token(Token = "0x600F71D")]
    [Address(RVA = "0xE37FD0", Offset = "0xE369D0", VA = "0x180E37FD0", Slot = "12")]
    public void RemoveSource(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71D token=0x600F71D RVA=0xE37FD0");
    }

    [Token(Token = "0x600F71E")]
    [Address(RVA = "0xE381D0", Offset = "0xE36BD0", VA = "0x180E381D0")]
    private void CleanupRenderer(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71E token=0x600F71E RVA=0xE381D0");
    }

    [Token(Token = "0x600F71F")]
    [Address(RVA = "0xE382E0", Offset = "0xE36CE0", VA = "0x180E382E0")]
    private void StartRendererFadeout(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F71F token=0x600F71F RVA=0xE382E0");
    }

    [Token(Token = "0x600F720")]
    [Address(RVA = "0xE38380", Offset = "0xE36D80", VA = "0x180E38380")]
    private void DropFadeoutRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F720 token=0x600F720 RVA=0xE38380");
    }

    [Token(Token = "0x600F721")]
    [Address(RVA = "0xE388B0", Offset = "0xE372B0", VA = "0x180E388B0", Slot = "15")]
    public bool Contains(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F721 token=0x600F721 RVA=0xE388B0");
    }

    [Token(Token = "0x600F722")]
    [Address(RVA = "0xE38920", Offset = "0xE37320", VA = "0x180E38920", Slot = "14")]
    public bool TryGetSource(int sourceId, out IVolumePropagationSourceReadOnly source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F722 token=0x600F722 RVA=0xE38920");
    }

    [Token(Token = "0x600F723")]
    [Address(RVA = "0xE38A60", Offset = "0xE37460", VA = "0x180E38A60", Slot = "10")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F723 token=0x600F723 RVA=0xE38A60");
    }

    [Token(Token = "0x600F724")]
    [Address(RVA = "0xE38C20", Offset = "0xE37620", VA = "0x180E38C20")]
    private void TickRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F724 token=0x600F724 RVA=0xE38C20");
    }

    [Token(Token = "0x600F725")]
    [Address(RVA = "0xE390F0", Offset = "0xE37AF0", VA = "0x180E390F0")]
    private void CommitPending()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F725 token=0x600F725 RVA=0xE390F0");
    }

    [Token(Token = "0x600F726")]
    [Address(RVA = "0xE39270", Offset = "0xE37C70", VA = "0x180E39270")]
    private void TickActiveSources(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F726 token=0x600F726 RVA=0xE39270");
    }

    [Token(Token = "0x600F727")]
    [Address(RVA = "0xE395E0", Offset = "0xE37FE0", VA = "0x180E395E0")]
    private void DistributeBudget(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F727 token=0x600F727 RVA=0xE395E0");
    }

    [Token(Token = "0x600F728")]
    [Address(RVA = "0xE39930", Offset = "0xE38330", VA = "0x180E39930")]
    private void FireIntervalEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F728 token=0x600F728 RVA=0xE39930");
    }

    [Token(Token = "0x600F729")]
    [Address(RVA = "0xE39DD0", Offset = "0xE387D0", VA = "0x180E39DD0")]
    private void EmitAllDeltas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F729 token=0x600F729 RVA=0xE39DD0");
    }

    [Token(Token = "0x600F72A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void EmitDeltaIfAny(VolumePropagationSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72A token=0x600F72A RVA=0x6C2000");
    }

    [Token(Token = "0x600F72B")]
    [Address(RVA = "0xE3A050", Offset = "0xE38A50", VA = "0x180E3A050")]
    private void FlushRenderer(int sourceId, VolumePropagationSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72B token=0x600F72B RVA=0xE3A050");
    }

    [Token(Token = "0x600F72C")]
    [Address(RVA = "0xE3A230", Offset = "0xE38C30", VA = "0x180E3A230")]
    private void CleanupExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72C token=0x600F72C RVA=0xE3A230");
    }

    [Token(Token = "0x600F72D")]
    [Address(RVA = "0xE3A520", Offset = "0xE38F20", VA = "0x180E3A520", Slot = "16")]
    public void EnumerateSnapshot(List<VolumeInitialSourceState> destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72D token=0x600F72D RVA=0xE3A520");
    }

    [Token(Token = "0x600F72E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    public void ApplyInitialState(VolumeInitialStateMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72E token=0x600F72E RVA=0x6C2000");
    }

    [Token(Token = "0x600F72F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public void ApplySpawn(VolumetricSystemSourceSpawnPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F72F token=0x600F72F RVA=0x6C2000");
    }

    [Token(Token = "0x600F730")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void ApplyDelta(VolumetricSystemSourceDeltaPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F730 token=0x600F730 RVA=0x6C2000");
    }

    [Token(Token = "0x600F731")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void ApplyRemove(VolumetricSystemSourceRemovePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F731 token=0x600F731 RVA=0x6C2000");
    }

    [Token(Token = "0x600F732")]
    [Address(RVA = "0xE3AA50", Offset = "0xE39450", VA = "0x180E3AA50", Slot = "21")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F732 token=0x600F732 RVA=0xE3AA50");
    }

    [Token(Token = "0x600F733")]
    [Address(RVA = "0xE3B100", Offset = "0xE39B00", VA = "0x180E3B100")]
    static VolumePropagationSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F733 token=0x600F733 RVA=0xE3B100");
    }
}
