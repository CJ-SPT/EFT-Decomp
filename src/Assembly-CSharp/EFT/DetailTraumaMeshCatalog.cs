// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.DependencyManager;
using EFT.Visual;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002107")]
[CreateAssetMenu(fileName = "DetailTraumaMeshCatalog", menuName = "Detail Trauma/Mesh Catalog")]
public sealed class DetailTraumaMeshCatalog : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2002108")]
    public sealed class HeadGroup
    {
        [Token(Token = "0x400BF39")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Spawned head object name. Filled from the source prefab.")]
        public string HeadName;

        [Token(Token = "0x400BF3A")]
        [FieldOffset(Offset = "0x18")]
        public SlotReplacement[] Replacements;

        [Token(Token = "0x600D58D")]
        [Address(RVA = "0xB6CCF0", Offset = "0xB6B6F0", VA = "0x180B6CCF0")]
        public HeadGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58D token=0x600D58D RVA=0xB6CCF0");
        }
    }

    [Serializable]
    [Token(Token = "0x2002109")]
    public sealed class SlotReplacement
    {
        [Token(Token = "0x400BF3B")]
        [FieldOffset(Offset = "0x10")]
        public EDetailTraumaSlot Slot;

        [Token(Token = "0x400BF3C")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Bundle loaded asynchronously at spawn.")]
        public string BundlePath;

        [Token(Token = "0x400BF3D")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Asset name inside the bundle. Filled from the prefab name.")]
        public string AssetName;

        [Token(Token = "0x400BF3E")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Optional particle for this slot. Empty uses the catalog default.")]
        public GameObject ParticlePrefab;

        [Token(Token = "0x400BF3F")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Optional sound for this slot. Empty uses the catalog default.")]
        public SoundBank Sound;

        [Token(Token = "0x17001EA1")]
        public bool HasSource
        {
            [Token(Token = "0x600D58E")]
            [Address(RVA = "0xB6CDB0", Offset = "0xB6B7B0", VA = "0x180B6CDB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58E token=0x600D58E RVA=0xB6CDB0"); }
        }

        [Token(Token = "0x17001EA2")]
        public string SourceKey
        {
            [Token(Token = "0x600D58F")]
            [Address(RVA = "0xB6CDD0", Offset = "0xB6B7D0", VA = "0x180B6CDD0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58F token=0x600D58F RVA=0xB6CDD0"); }
        }

        [Token(Token = "0x600D590")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SlotReplacement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D590 token=0x600D590 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200210A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400BF40")]
        [FieldOffset(Offset = "0x10")]
        public DetailTraumaMeshCatalog _003C_003E4__this;

        [Token(Token = "0x400BF41")]
        [FieldOffset(Offset = "0x18")]
        public string key;

        [Token(Token = "0x400BF42")]
        [FieldOffset(Offset = "0x20")]
        public string bundlePath;

        [Token(Token = "0x400BF43")]
        [FieldOffset(Offset = "0x28")]
        public string assetName;

        [Token(Token = "0x600D591")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D591 token=0x600D591 RVA=0x6C2000");
        }

        [Token(Token = "0x600D592")]
        [Address(RVA = "0xB6CE20", Offset = "0xB6B820", VA = "0x180B6CE20")]
        internal void _003CBeginLoad_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D592 token=0x600D592 RVA=0xB6CE20");
        }
    }

    [Token(Token = "0x400BF32")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<string, LoddedSkin> _loadedPrefabs;

    [Token(Token = "0x400BF33")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<string, List<Action>> _pendingLoads;

    [Token(Token = "0x400BF34")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, DependencyGraph<Diz.Resources.IEasyBundle>.Token> _retainedBundles;

    [Token(Token = "0x400BF35")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("One group per head. Match by the spawned head object name.")]
    public HeadGroup[] Heads;

    [Token(Token = "0x400BF36")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Replacements used when the head has no own group, or that group has no bundle for the slot.")]
    public SlotReplacement[] DefaultReplacements;

    [Token(Token = "0x400BF37")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Particle prefab played when the slot has no own particle.")]
    public GameObject DefaultParticlePrefab;

    [Token(Token = "0x400BF38")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Sound played when the slot has no own sound.")]
    public SoundBank DefaultSound;

    [Token(Token = "0x600D577")]
    [Address(RVA = "0xB6B110", Offset = "0xB69B10", VA = "0x180B6B110")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D577 token=0x600D577 RVA=0xB6B110");
    }

    [Token(Token = "0x600D578")]
    [Address(RVA = "0xB6B120", Offset = "0xB69B20", VA = "0x180B6B120")]
    private void EnsureRuntimeCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D578 token=0x600D578 RVA=0xB6B120");
    }

    [Token(Token = "0x600D579")]
    [Address(RVA = "0xB6B320", Offset = "0xB69D20", VA = "0x180B6B320")]
    public bool TryGetReplacement(string headName, EDetailTraumaSlot slot, out SlotReplacement replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D579 token=0x600D579 RVA=0xB6B320");
    }

    [Token(Token = "0x600D57A")]
    [Address(RVA = "0xB6B3B0", Offset = "0xB69DB0", VA = "0x180B6B3B0")]
    public GameObject ResolveParticle(string headName, EDetailTraumaSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57A token=0x600D57A RVA=0xB6B3B0");
    }

    [Token(Token = "0x600D57B")]
    [Address(RVA = "0xB6B460", Offset = "0xB69E60", VA = "0x180B6B460")]
    public SoundBank ResolveSound(string headName, EDetailTraumaSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57B token=0x600D57B RVA=0xB6B460");
    }

    [Token(Token = "0x600D57C")]
    [Address(RVA = "0xB6B510", Offset = "0xB69F10", VA = "0x180B6B510")]
    public void CollectPrefabs(string headName, Action<SlotReplacement> collect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57C token=0x600D57C RVA=0xB6B510");
    }

    [Token(Token = "0x600D57D")]
    [Address(RVA = "0xB6B610", Offset = "0xB6A010", VA = "0x180B6B610")]
    public void CollectParticles(string headName, List<GameObject> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57D token=0x600D57D RVA=0xB6B610");
    }

    [Token(Token = "0x600D57E")]
    [Address(RVA = "0xB6B710", Offset = "0xB6A110", VA = "0x180B6B710")]
    public bool TryGetPrefab(SlotReplacement replacement, out LoddedSkin prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57E token=0x600D57E RVA=0xB6B710");
    }

    [Token(Token = "0x600D57F")]
    [Address(RVA = "0xB6B8E0", Offset = "0xB6A2E0", VA = "0x180B6B8E0")]
    public bool IsPrefabLoading(SlotReplacement replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D57F token=0x600D57F RVA=0xB6B8E0");
    }

    [Token(Token = "0x600D580")]
    [Address(RVA = "0xB6B9C0", Offset = "0xB6A3C0", VA = "0x180B6B9C0")]
    public void RequestPrefab(SlotReplacement replacement, Action onReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D580 token=0x600D580 RVA=0xB6B9C0");
    }

    [Token(Token = "0x600D581")]
    [Address(RVA = "0xB6BC20", Offset = "0xB6A620", VA = "0x180B6BC20")]
    private void BeginLoad(SlotReplacement replacement, string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D581 token=0x600D581 RVA=0xB6BC20");
    }

    [Token(Token = "0x600D582")]
    [Address(RVA = "0xB6BFD0", Offset = "0xB6A9D0", VA = "0x180B6BFD0")]
    private void CompleteLoad(string key, LoddedSkin prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D582 token=0x600D582 RVA=0xB6BFD0");
    }

    [Token(Token = "0x600D583")]
    [Address(RVA = "0xB6C260", Offset = "0xB6AC60", VA = "0x180B6C260")]
    private bool TryFindReplacement(SlotReplacement[] replacements, EDetailTraumaSlot slot, out SlotReplacement replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D583 token=0x600D583 RVA=0xB6C260");
    }

    [Token(Token = "0x600D584")]
    [Address(RVA = "0xB6C330", Offset = "0xB6AD30", VA = "0x180B6C330")]
    private bool TryFindParticle(SlotReplacement[] replacements, EDetailTraumaSlot slot, out GameObject particlePrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D584 token=0x600D584 RVA=0xB6C330");
    }

    [Token(Token = "0x600D585")]
    [Address(RVA = "0xB6C4D0", Offset = "0xB6AED0", VA = "0x180B6C4D0")]
    private bool TryFindSound(SlotReplacement[] replacements, EDetailTraumaSlot slot, out SoundBank sound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D585 token=0x600D585 RVA=0xB6C4D0");
    }

    [Token(Token = "0x600D586")]
    [Address(RVA = "0xB6C670", Offset = "0xB6B070", VA = "0x180B6C670")]
    private HeadGroup FindGroup(string headName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D586 token=0x600D586 RVA=0xB6C670");
    }

    [Token(Token = "0x600D587")]
    [Address(RVA = "0xB6C830", Offset = "0xB6B230", VA = "0x180B6C830")]
    private string NormalizeName(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D587 token=0x600D587 RVA=0xB6C830");
    }

    [Token(Token = "0x600D588")]
    [Address(RVA = "0xB6C8C0", Offset = "0xB6B2C0", VA = "0x180B6C8C0")]
    private void CollectGroupPrefabs(HeadGroup group, Action<SlotReplacement> collect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D588 token=0x600D588 RVA=0xB6C8C0");
    }

    [Token(Token = "0x600D589")]
    [Address(RVA = "0xB6C950", Offset = "0xB6B350", VA = "0x180B6C950")]
    private static void CollectReplacementParticles(List<GameObject> result, SlotReplacement[] replacements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D589 token=0x600D589 RVA=0xB6C950");
    }

    [Token(Token = "0x600D58A")]
    [Address(RVA = "0xB6C9C0", Offset = "0xB6B3C0", VA = "0x180B6C9C0")]
    private static void AddParticle(List<GameObject> result, GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58A token=0x600D58A RVA=0xB6C9C0");
    }

    [Token(Token = "0x600D58B")]
    [Address(RVA = "0xB6CAD0", Offset = "0xB6B4D0", VA = "0x180B6CAD0")]
    private void CollectSlotPrefabs(SlotReplacement[] replacements, Action<SlotReplacement> collect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58B token=0x600D58B RVA=0xB6CAD0");
    }

    [Token(Token = "0x600D58C")]
    [Address(RVA = "0xB6CB60", Offset = "0xB6B560", VA = "0x180B6CB60")]
    public DetailTraumaMeshCatalog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D58C token=0x600D58C RVA=0xB6CB60");
    }
}
