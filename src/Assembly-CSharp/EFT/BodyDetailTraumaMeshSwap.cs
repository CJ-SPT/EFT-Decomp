// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Visual;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002103")]
public sealed class BodyDetailTraumaMeshSwap : MonoBehaviour, IDetailTraumaMeshPresenter
{
    [Token(Token = "0x2002104")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400BF2B")]
        [FieldOffset(Offset = "0x10")]
        public BodyDetailTraumaMeshSwap _003C_003E4__this;

        [Token(Token = "0x400BF2C")]
        [FieldOffset(Offset = "0x18")]
        public int version;

        [Token(Token = "0x400BF2D")]
        [FieldOffset(Offset = "0x20")]
        public ClientGameWorld world;

        [Token(Token = "0x600D572")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D572 token=0x600D572 RVA=0x6C2000");
        }

        [Token(Token = "0x600D573")]
        [Address(RVA = "0xB6AC70", Offset = "0xB69670", VA = "0x180B6AC70")]
        internal void _003CPreloadForSkin_003Eb__0(DetailTraumaMeshCatalog catalog)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D573 token=0x600D573 RVA=0xB6AC70");
        }
    }

    [Token(Token = "0x2002105")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400BF2E")]
        [FieldOffset(Offset = "0x10")]
        public BodyDetailTraumaMeshSwap _003C_003E4__this;

        [Token(Token = "0x400BF2F")]
        [FieldOffset(Offset = "0x18")]
        public int version;

        [Token(Token = "0x600D574")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D574 token=0x600D574 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002106")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_1
    {
        [Token(Token = "0x400BF30")]
        [FieldOffset(Offset = "0x10")]
        public DetailTraumaMeshCatalog.SlotReplacement captured;

        [Token(Token = "0x400BF31")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600D575")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D575 token=0x600D575 RVA=0x6C2000");
        }

        [Token(Token = "0x600D576")]
        [Address(RVA = "0xB6AE90", Offset = "0xB69890", VA = "0x180B6AE90")]
        internal void _003CQueueHeadPrefabs_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D576 token=0x600D576 RVA=0xB6AE90");
        }
    }

    [Token(Token = "0x400BF1D")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<EDetailTraumaSlot, byte> _stages;

    [Token(Token = "0x400BF1E")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<string, LoddedSkin> _deformedByKey;

    [Token(Token = "0x400BF1F")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<DetailTraumaMeshCatalog.SlotReplacement> _pendingBuilds;

    [Token(Token = "0x400BF20")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<Renderer> _removedRenderers;

    [Token(Token = "0x400BF21")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<Renderer> _addedRenderers;

    [Token(Token = "0x400BF22")]
    [FieldOffset(Offset = "0x48")]
    private PlayerBody _body;

    [Token(Token = "0x400BF23")]
    [FieldOffset(Offset = "0x50")]
    private LoddedSkin _intactHead;

    [Token(Token = "0x400BF24")]
    [FieldOffset(Offset = "0x58")]
    private string _headName;

    [Token(Token = "0x400BF25")]
    [FieldOffset(Offset = "0x60")]
    private string _visibleDeformedKey;

    [Token(Token = "0x400BF26")]
    [FieldOffset(Offset = "0x68")]
    private int _bindVersion;

    [Token(Token = "0x400BF27")]
    [FieldOffset(Offset = "0x6C")]
    private int _framesUntilNextBuild;

    [Token(Token = "0x400BF28")]
    [FieldOffset(Offset = "0x70")]
    private EDetailTraumaSlot _lastSlot;

    [Token(Token = "0x400BF29")]
    [FieldOffset(Offset = "0x71")]
    private bool _hasLastSlot;

    [Token(Token = "0x400BF2A")]
    [FieldOffset(Offset = "0x78")]
    private DetailTraumaMeshCatalog _catalog;

    [Token(Token = "0x600D558")]
    [Address(RVA = "0xB66E20", Offset = "0xB65820", VA = "0x180B66E20")]
    public void Init(PlayerBody body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D558 token=0x600D558 RVA=0xB66E20");
    }

    [Token(Token = "0x600D559")]
    [Address(RVA = "0xB67020", Offset = "0xB65A20", VA = "0x180B67020")]
    public void Bind(LoddedSkin head)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D559 token=0x600D559 RVA=0xB67020");
    }

    [Token(Token = "0x600D55A")]
    [Address(RVA = "0xB67260", Offset = "0xB65C60", VA = "0x180B67260")]
    private void PreloadForSkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55A token=0x600D55A RVA=0xB67260");
    }

    [Token(Token = "0x600D55B")]
    [Address(RVA = "0xB67470", Offset = "0xB65E70", VA = "0x180B67470")]
    private void QueueHeadPrefabs(int version)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55B token=0x600D55B RVA=0xB67470");
    }

    [Token(Token = "0x600D55C")]
    [Address(RVA = "0xB67900", Offset = "0xB66300", VA = "0x180B67900")]
    private void OnPrefabReady(DetailTraumaMeshCatalog.SlotReplacement replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55C token=0x600D55C RVA=0xB67900");
    }

    [Token(Token = "0x600D55D")]
    [Address(RVA = "0xB67A90", Offset = "0xB66490", VA = "0x180B67A90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55D token=0x600D55D RVA=0xB67A90");
    }

    [Token(Token = "0x600D55E")]
    [Address(RVA = "0xB67B00", Offset = "0xB66500", VA = "0x180B67B00")]
    private void BuildNextHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55E token=0x600D55E RVA=0xB67B00");
    }

    [Token(Token = "0x600D55F")]
    [Address(RVA = "0xB67DB0", Offset = "0xB667B0", VA = "0x180B67DB0")]
    private void CreateDeformed(string sourceKey, LoddedSkin prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D55F token=0x600D55F RVA=0xB67DB0");
    }

    [Token(Token = "0x600D560")]
    [Address(RVA = "0xB681D0", Offset = "0xB66BD0", VA = "0x180B681D0", Slot = "4")]
    public void Apply(EDetailTraumaSlot slot, byte stage, bool playParticles, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D560 token=0x600D560 RVA=0xB681D0");
    }

    [Token(Token = "0x600D561")]
    [Address(RVA = "0xB682E0", Offset = "0xB66CE0", VA = "0x180B682E0")]
    private void PlayParticles(EDetailTraumaSlot slot, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D561 token=0x600D561 RVA=0xB682E0");
    }

    [Token(Token = "0x600D562")]
    [Address(RVA = "0xB685A0", Offset = "0xB66FA0", VA = "0x180B685A0")]
    private void PlayStageSound(EDetailTraumaSlot slot, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D562 token=0x600D562 RVA=0xB685A0");
    }

    [Token(Token = "0x600D563")]
    [Address(RVA = "0xB68BB0", Offset = "0xB675B0", VA = "0x180B68BB0", Slot = "5")]
    public void ResetVisuals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D563 token=0x600D563 RVA=0xB68BB0");
    }

    [Token(Token = "0x600D564")]
    [Address(RVA = "0xB68C10", Offset = "0xB67610", VA = "0x180B68C10", Slot = "6")]
    public bool CanSwap(EDetailTraumaSlot slot, out string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D564 token=0x600D564 RVA=0xB68C10");
    }

    [Token(Token = "0x600D565")]
    [Address(RVA = "0xB69110", Offset = "0xB67B10", VA = "0x180B69110")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D565 token=0x600D565 RVA=0xB69110");
    }

    [Token(Token = "0x600D566")]
    [Address(RVA = "0xB69170", Offset = "0xB67B70", VA = "0x180B69170")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D566 token=0x600D566 RVA=0xB69170");
    }

    [Token(Token = "0x600D567")]
    [Address(RVA = "0xB69180", Offset = "0xB67B80", VA = "0x180B69180")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D567 token=0x600D567 RVA=0xB69180");
    }

    [Token(Token = "0x600D568")]
    [Address(RVA = "0xB69190", Offset = "0xB67B90", VA = "0x180B69190")]
    private void TryShowSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D568 token=0x600D568 RVA=0xB69190");
    }

    [Token(Token = "0x600D569")]
    [Address(RVA = "0xB69590", Offset = "0xB67F90", VA = "0x180B69590")]
    private void ShowDeformed(string sourceKey, LoddedSkin skin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D569 token=0x600D569 RVA=0xB69590");
    }

    [Token(Token = "0x600D56A")]
    [Address(RVA = "0xB69720", Offset = "0xB68120", VA = "0x180B69720")]
    private void ShowIntact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56A token=0x600D56A RVA=0xB69720");
    }

    [Token(Token = "0x600D56B")]
    [Address(RVA = "0xB699A0", Offset = "0xB683A0", VA = "0x180B699A0")]
    private void ReplaceVisibleRenderers(LoddedSkin previous, LoddedSkin next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56B token=0x600D56B RVA=0xB699A0");
    }

    [Token(Token = "0x600D56C")]
    [Address(RVA = "0xB69C20", Offset = "0xB68620", VA = "0x180B69C20")]
    private void HideRenderers(LoddedSkin skin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56C token=0x600D56C RVA=0xB69C20");
    }

    [Token(Token = "0x600D56D")]
    [Address(RVA = "0xB69EA0", Offset = "0xB688A0", VA = "0x180B69EA0")]
    private void CollectRenderers(LoddedSkin skin, List<Renderer> destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56D token=0x600D56D RVA=0xB69EA0");
    }

    [Token(Token = "0x600D56E")]
    [Address(RVA = "0xB6A180", Offset = "0xB68B80", VA = "0x180B6A180")]
    private void ClearDeformed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56E token=0x600D56E RVA=0xB6A180");
    }

    [Token(Token = "0x600D56F")]
    [Address(RVA = "0xB6A4A0", Offset = "0xB68EA0", VA = "0x180B6A4A0")]
    private bool TrySelectReplacement(DetailTraumaMeshCatalog catalog, out DetailTraumaMeshCatalog.SlotReplacement replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D56F token=0x600D56F RVA=0xB6A4A0");
    }

    [Token(Token = "0x600D570")]
    [Address(RVA = "0xB6A7A0", Offset = "0xB691A0", VA = "0x180B6A7A0")]
    private DetailTraumaMeshCatalog.SlotReplacement FindReplacement(DetailTraumaMeshCatalog catalog, EDetailTraumaSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D570 token=0x600D570 RVA=0xB6A7A0");
    }

    [Token(Token = "0x600D571")]
    [Address(RVA = "0xB6A830", Offset = "0xB69230", VA = "0x180B6A830")]
    public BodyDetailTraumaMeshSwap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D571 token=0x600D571 RVA=0xB6A830");
    }
}
