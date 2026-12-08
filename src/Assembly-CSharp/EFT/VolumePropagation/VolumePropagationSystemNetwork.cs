// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.VolumePropagation.Rendering;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002781")]
public sealed class VolumePropagationSystemNetwork : IVolumePropagationSystem, IDisposable
{
    [Token(Token = "0x2002782")]
    private sealed class ClientVolumeSource : IVolumePropagationSourceReadOnly
    {
        [Token(Token = "0x400DDAB")]
        [FieldOffset(Offset = "0x10")]
        private readonly List<VoxelUnit> _renderable;

        [Token(Token = "0x400DDAC")]
        [FieldOffset(Offset = "0x18")]
        private readonly IVolumePropagationSettings _settings;

        [Token(Token = "0x400DDAD")]
        [FieldOffset(Offset = "0x20")]
        private readonly float _unitSize;

        [Token(Token = "0x400DDAE")]
        [FieldOffset(Offset = "0x24")]
        private float _currentReachRadius;

        [Token(Token = "0x400DDAF")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private readonly int SourceId__BackingField;

        [Token(Token = "0x400DDB0")]
        [FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private readonly Vector3 Position__BackingField;

        [Token(Token = "0x400DDB1")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private readonly byte PresetId__BackingField;

        [Token(Token = "0x400DDB2")]
        [FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private readonly float StartRemoteTime__BackingField;

        [Token(Token = "0x17002402")]
        public int SourceId
        {
            [Token(Token = "0x600F750")]
            [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600F750 nativeRVA=0x75EB90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SourceId__BackingField;
            }
        }

        [Token(Token = "0x17002403")]
        public Vector3 Position
        {
            [Token(Token = "0x600F751")]
            [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0", Slot = "5")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F751 token=0x600F751 RVA=0xE3D2E0"); }
        }

        [Token(Token = "0x17002404")]
        public float Lifetime
        {
            [Token(Token = "0x600F752")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F752 token=0x600F752 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x17002405")]
        public float CurrentReachRadius
        {
            [Token(Token = "0x600F753")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "7")]
            get
            {
                // Reimplemented token=0x0600F753 nativeRVA=0x8CD1E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._currentReachRadius;
            }
        }

        [Token(Token = "0x17002406")]
        public bool IsAlive
        {
            [Token(Token = "0x600F754")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
            get
            {
                // Reimplemented token=0x0600F754 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17002407")]
        public IVolumePropagationSettings Settings
        {
            [Token(Token = "0x600F755")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            get
            {
                // Reimplemented token=0x0600F755 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._settings;
            }
        }

        [Token(Token = "0x17002408")]
        public byte PresetId
        {
            [Token(Token = "0x600F756")]
            [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600F756 nativeRVA=0x73CB70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.PresetId__BackingField;
            }
        }

        [Token(Token = "0x17002409")]
        public float StartRemoteTime
        {
            [Token(Token = "0x600F757")]
            [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600F757 nativeRVA=0x715F20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.StartRemoteTime__BackingField;
            }
        }

        [Token(Token = "0x1700240A")]
        public IReadOnlyList<VoxelUnit> RenderableVoxels
        {
            [Token(Token = "0x600F758")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "11")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F758 token=0x600F758 RVA=0x747140"); }
        }

        [Token(Token = "0x600F759")]
        [Address(RVA = "0xE3D300", Offset = "0xE3BD00", VA = "0x180E3D300")]
        public ClientVolumeSource(int sourceId, Vector3 position, byte presetId, IVolumeSourceSettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F759 token=0x600F759 RVA=0xE3D300");
        }

        [Token(Token = "0x600F75A")]
        [Address(RVA = "0xE3D4B0", Offset = "0xE3BEB0", VA = "0x180E3D4B0")]
        public int AppendVoxels(IReadOnlyList<VoxelUnit> voxels, int fromIndex, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F75A token=0x600F75A RVA=0xE3D4B0");
        }

        [Token(Token = "0x600F75B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        public bool IsFilled(int x, int y, int z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F75B token=0x600F75B RVA=0x6C3680");
        }

        [Token(Token = "0x600F75C")]
        [Address(RVA = "0xE3D6B0", Offset = "0xE3C0B0", VA = "0x180E3D6B0")]
        private void UpdateReachRadius(VoxelUnit v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F75C token=0x600F75C RVA=0xE3D6B0");
        }
    }

    [Token(Token = "0x400DDA6")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, ClientVolumeSource> _sources;

    [Token(Token = "0x400DDA7")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, IVolumeRenderer> _renderers;

    [Token(Token = "0x400DDA8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<int, IReadOnlyList<IPlayer>> m_OnCollisionTick;

    [Token(Token = "0x400DDA9")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<int> m_OnSourceExpired;

    [Token(Token = "0x400DDAA")]
    [FieldOffset(Offset = "0x30")]
    private List<int> _renderersToRemove;

    [Token(Token = "0x17002400")]
    public int ActiveSourceCount
    {
        [Token(Token = "0x600F73C")]
        [Address(RVA = "0xE3B890", Offset = "0xE3A290", VA = "0x180E3B890", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73C token=0x600F73C RVA=0xE3B890"); }
    }

    [Token(Token = "0x17002401")]
    public IEnumerable<IVolumePropagationSourceReadOnly> ActiveSources
    {
        [Token(Token = "0x600F73D")]
        [Address(RVA = "0xE3B8E0", Offset = "0xE3A2E0", VA = "0x180E3B8E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73D token=0x600F73D RVA=0xE3B8E0"); }
    }

    [Token(Token = "0x140002E6")]
    public event Action<int, IReadOnlyList<IPlayer>> OnCollisionTick
    {
        [Token(Token = "0x600F738")]
        [Address(RVA = "0xE3B450", Offset = "0xE39E50", VA = "0x180E3B450", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F738 token=0x600F738 RVA=0xE3B450"); }
        [Token(Token = "0x600F739")]
        [Address(RVA = "0xE3B560", Offset = "0xE39F60", VA = "0x180E3B560", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F739 token=0x600F739 RVA=0xE3B560"); }
    }

    [Token(Token = "0x140002E7")]
    public event Action<int> OnSourceExpired
    {
        [Token(Token = "0x600F73A")]
        [Address(RVA = "0xE3B670", Offset = "0xE3A070", VA = "0x180E3B670", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73A token=0x600F73A RVA=0xE3B670"); }
        [Token(Token = "0x600F73B")]
        [Address(RVA = "0xE3B780", Offset = "0xE3A180", VA = "0x180E3B780", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73B token=0x600F73B RVA=0xE3B780"); }
    }

    [Token(Token = "0x600F73E")]
    [Address(RVA = "0xE3B930", Offset = "0xE3A330", VA = "0x180E3B930", Slot = "10")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73E token=0x600F73E RVA=0xE3B930");
    }

    [Token(Token = "0x600F73F")]
    [Address(RVA = "0xC3AF50", Offset = "0xC39950", VA = "0x180C3AF50", Slot = "11")]
    public int RegisterSource(IVolumeSourceSettings sourceSettings, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F73F token=0x600F73F RVA=0xC3AF50");
    }

    [Token(Token = "0x600F740")]
    [Address(RVA = "0xE3B950", Offset = "0xE3A350", VA = "0x180E3B950", Slot = "12")]
    public void RemoveSource(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F740 token=0x600F740 RVA=0xE3B950");
    }

    [Token(Token = "0x600F741")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void FreezeSource(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F741 token=0x600F741 RVA=0x6C2000");
    }

    [Token(Token = "0x600F742")]
    [Address(RVA = "0xE3B960", Offset = "0xE3A360", VA = "0x180E3B960", Slot = "14")]
    public bool TryGetSource(int sourceId, out IVolumePropagationSourceReadOnly source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F742 token=0x600F742 RVA=0xE3B960");
    }

    [Token(Token = "0x600F743")]
    [Address(RVA = "0xE3BAA0", Offset = "0xE3A4A0", VA = "0x180E3BAA0", Slot = "15")]
    public bool Contains(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F743 token=0x600F743 RVA=0xE3BAA0");
    }

    [Token(Token = "0x600F744")]
    [Address(RVA = "0xE3BB10", Offset = "0xE3A510", VA = "0x180E3BB10", Slot = "16")]
    public void EnumerateSnapshot(List<VolumeInitialSourceState> destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F744 token=0x600F744 RVA=0xE3BB10");
    }

    [Token(Token = "0x600F745")]
    [Address(RVA = "0xE3BB80", Offset = "0xE3A580", VA = "0x180E3BB80", Slot = "17")]
    public void ApplyInitialState(VolumeInitialStateMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F745 token=0x600F745 RVA=0xE3BB80");
    }

    [Token(Token = "0x600F746")]
    [Address(RVA = "0xE3BE20", Offset = "0xE3A820", VA = "0x180E3BE20", Slot = "18")]
    public void ApplySpawn(VolumetricSystemSourceSpawnPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F746 token=0x600F746 RVA=0xE3BE20");
    }

    [Token(Token = "0x600F747")]
    [Address(RVA = "0xE3BE60", Offset = "0xE3A860", VA = "0x180E3BE60", Slot = "19")]
    public void ApplyDelta(VolumetricSystemSourceDeltaPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F747 token=0x600F747 RVA=0xE3BE60");
    }

    [Token(Token = "0x600F748")]
    [Address(RVA = "0xE3B950", Offset = "0xE3A350", VA = "0x180E3B950", Slot = "20")]
    public void ApplyRemove(VolumetricSystemSourceRemovePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F748 token=0x600F748 RVA=0xE3B950");
    }

    [Token(Token = "0x600F749")]
    [Address(RVA = "0xE3BF50", Offset = "0xE3A950", VA = "0x180E3BF50")]
    private void CreateOrReplaceSource(int sourceId, Vector3 position, byte presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F749 token=0x600F749 RVA=0xE3BF50");
    }

    [Token(Token = "0x600F74A")]
    [Address(RVA = "0xE3C330", Offset = "0xE3AD30", VA = "0x180E3C330")]
    private void AppendToRenderer(int sourceId, ClientVolumeSource view, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74A token=0x600F74A RVA=0xE3C330");
    }

    [Token(Token = "0x600F74B")]
    [Address(RVA = "0xE3C400", Offset = "0xE3AE00", VA = "0x180E3C400")]
    private void DropSource(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74B token=0x600F74B RVA=0xE3C400");
    }

    [Token(Token = "0x600F74C")]
    [Address(RVA = "0xE3C4C0", Offset = "0xE3AEC0", VA = "0x180E3C4C0")]
    private void UpdateRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74C token=0x600F74C RVA=0xE3C4C0");
    }

    [Token(Token = "0x600F74D")]
    [Address(RVA = "0xE3C790", Offset = "0xE3B190", VA = "0x180E3C790")]
    private void DropFadeoutRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74D token=0x600F74D RVA=0xE3C790");
    }

    [Token(Token = "0x600F74E")]
    [Address(RVA = "0xE3CDC0", Offset = "0xE3B7C0", VA = "0x180E3CDC0", Slot = "21")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74E token=0x600F74E RVA=0xE3CDC0");
    }

    [Token(Token = "0x600F74F")]
    [Address(RVA = "0xE3D0F0", Offset = "0xE3BAF0", VA = "0x180E3D0F0")]
    public VolumePropagationSystemNetwork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F74F token=0x600F74F RVA=0xE3D0F0");
    }
}
