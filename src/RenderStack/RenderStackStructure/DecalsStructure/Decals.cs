// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Utils;
using UnityEngine.SceneManagement;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x2000320")]
public class Decals : IDecals, IRenderStackObjectHost<StaticDeferredDecal>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x2000321")]
    private sealed class Entry
    {
        [Token(Token = "0x40014FB")]
        [FieldOffset(Offset = "0x10")]
        public bool Active;

        [Token(Token = "0x40014FC")]
        [FieldOffset(Offset = "0x11")]
        public bool Dirty;

        [Token(Token = "0x40014FD")]
        [FieldOffset(Offset = "0x12")]
        public bool Removed;

        [Token(Token = "0x6001504")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Entry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001504 token=0x6001504 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40014EE")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<DecalsRenderer> _renderers;

    [Token(Token = "0x40014EF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<StaticDeferredDecal, Entry> _decals;

    [Token(Token = "0x40014F0")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<StaticDeferredDecal> _pending;

    [Token(Token = "0x40014F1")]
    [FieldOffset(Offset = "0x28")]
    private readonly DecalBatches _batches;

    [Token(Token = "0x40014F2")]
    [FieldOffset(Offset = "0x30")]
    private readonly Texture2DListStorage _mainTextures;

    [Token(Token = "0x40014F3")]
    [FieldOffset(Offset = "0x38")]
    private readonly Texture2DListStorage _bumpTextures;

    [Token(Token = "0x40014F4")]
    [FieldOffset(Offset = "0x40")]
    private readonly LoadedSceneObjects<StaticDeferredDecal> _loaded;

    [Token(Token = "0x40014F5")]
    [FieldOffset(Offset = "0x48")]
    private bool _ready;

    [Token(Token = "0x40014F6")]
    [FieldOffset(Offset = "0x49")]
    private bool _failed;

    [Token(Token = "0x40014F7")]
    [FieldOffset(Offset = "0x4A")]
    private bool _disposed;

    [Token(Token = "0x40014F8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly DecalsProfile Profile__BackingField;

    [Token(Token = "0x40014F9")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int Count__BackingField;

    [Token(Token = "0x40014FA")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private int CommandVersion__BackingField;

    [Token(Token = "0x170007E6")]
    public DecalsProfile Profile
    {
        [Token(Token = "0x60014EA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014EA nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170007E7")]
    public bool IsReady
    {
        [Token(Token = "0x60014EB")]
        [Address(RVA = "0x4A31D50", Offset = "0x4A30750", VA = "0x184A31D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EB token=0x60014EB RVA=0x4A31D50"); }
    }

    [Token(Token = "0x170007E8")]
    public bool HasFailed
    {
        [Token(Token = "0x60014EC")]
        [Address(RVA = "0x181C230", Offset = "0x181AC30", VA = "0x18181C230")]
        get
        {
            // Reimplemented token=0x060014EC nativeRVA=0x181C230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._failed;
        }
    }

    [Token(Token = "0x170007E9")]
    public int Count
    {
        [Token(Token = "0x60014ED")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014ED nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Count__BackingField;
        }
        [Token(Token = "0x60014EE")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014EE nativeRVA=0xCC40B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Count__BackingField = value;
        }
    }

    [Token(Token = "0x170007EA")]
    internal int CommandVersion
    {
        [Token(Token = "0x60014EF")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014EF nativeRVA=0x702D00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CommandVersion__BackingField;
        }
        [Token(Token = "0x60014F0")]
        [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014F0 nativeRVA=0x702D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.CommandVersion__BackingField = value;
        }
    }

    [Token(Token = "0x170007EB")]
    internal IReadOnlyList<DecalBatch> Batches
    {
        [Token(Token = "0x60014F1")]
        [Address(RVA = "0x4A31D70", Offset = "0x4A30770", VA = "0x184A31D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F1 token=0x60014F1 RVA=0x4A31D70"); }
    }

    [Token(Token = "0x60014F2")]
    [Address(RVA = "0x4A31E00", Offset = "0x4A30800", VA = "0x184A31E00")]
    public Decals(DecalsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F2 token=0x60014F2 RVA=0x4A31E00");
    }

    [Token(Token = "0x60014F3")]
    [Address(RVA = "0x4A323E0", Offset = "0x4A30DE0", VA = "0x184A323E0", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F3 token=0x60014F3 RVA=0x4A323E0");
    }

    [Token(Token = "0x60014F4")]
    [Address(RVA = "0x4A32930", Offset = "0x4A31330", VA = "0x184A32930", Slot = "10")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F4 token=0x60014F4 RVA=0x4A32930");
    }

    [Token(Token = "0x60014F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F5 token=0x60014F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60014F6")]
    [Address(RVA = "0x4A32A60", Offset = "0x4A31460", VA = "0x184A32A60", Slot = "13")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F6 token=0x60014F6 RVA=0x4A32A60");
    }

    [Token(Token = "0x60014F7")]
    [Address(RVA = "0x4A32D50", Offset = "0x4A31750", VA = "0x184A32D50", Slot = "4")]
    public void Register(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F7 token=0x60014F7 RVA=0x4A32D50");
    }

    [Token(Token = "0x60014F8")]
    [Address(RVA = "0x4A32DA0", Offset = "0x4A317A0", VA = "0x184A32DA0", Slot = "5")]
    public void Unregister(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F8 token=0x60014F8 RVA=0x4A32DA0");
    }

    [Token(Token = "0x60014F9")]
    [Address(RVA = "0x4A32E60", Offset = "0x4A31860", VA = "0x184A32E60", Slot = "6")]
    public void Changed(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F9 token=0x60014F9 RVA=0x4A32E60");
    }

    [Token(Token = "0x60014FA")]
    [Address(RVA = "0x4A32EB0", Offset = "0x4A318B0", VA = "0x184A32EB0", Slot = "8")]
    public void Collect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FA token=0x60014FA RVA=0x4A32EB0");
    }

    [Token(Token = "0x60014FB")]
    [Address(RVA = "0x4A33000", Offset = "0x4A31A00", VA = "0x184A33000", Slot = "9")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FB token=0x60014FB RVA=0x4A33000");
    }

    [Token(Token = "0x60014FC")]
    [Address(RVA = "0x4A333D0", Offset = "0x4A31DD0", VA = "0x184A333D0")]
    internal void RemoveDecal(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FC token=0x60014FC RVA=0x4A333D0");
    }

    [Token(Token = "0x60014FD")]
    [Address(RVA = "0x4A335A0", Offset = "0x4A31FA0", VA = "0x184A335A0")]
    private void Queue(StaticDeferredDecal decal, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FD token=0x60014FD RVA=0x4A335A0");
    }

    [Token(Token = "0x60014FE")]
    [Address(RVA = "0x4A33780", Offset = "0x4A32180", VA = "0x184A33780")]
    private void ApplyChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FE token=0x60014FE RVA=0x4A33780");
    }

    [Token(Token = "0x60014FF")]
    [Address(RVA = "0x4A33B70", Offset = "0x4A32570", VA = "0x184A33B70")]
    private void InvalidateRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FF token=0x60014FF RVA=0x4A33B70");
    }

    [Token(Token = "0x6001500")]
    [Address(RVA = "0x4A33CD0", Offset = "0x4A326D0", VA = "0x184A33CD0")]
    private void OnSceneUnloaded(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001500 token=0x6001500 RVA=0x4A33CD0");
    }

    [Token(Token = "0x6001501")]
    [Address(RVA = "0x4A33FE0", Offset = "0x4A329E0", VA = "0x184A33FE0")]
    private bool UpdateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001501 token=0x6001501 RVA=0x4A33FE0");
    }

    [Token(Token = "0x6001502")]
    [Address(RVA = "0x4A34250", Offset = "0x4A32C50", VA = "0x184A34250")]
    private void Prepare(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001502 token=0x6001502 RVA=0x4A34250");
    }

    [Token(Token = "0x6001503")]
    [Address(RVA = "0x4A342F0", Offset = "0x4A32CF0", VA = "0x184A342F0")]
    [CompilerGenerated]
    private void _003CCreateRenderer_003Eb__29_0(DecalsRenderer item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001503 token=0x6001503 RVA=0x4A342F0");
    }
}
