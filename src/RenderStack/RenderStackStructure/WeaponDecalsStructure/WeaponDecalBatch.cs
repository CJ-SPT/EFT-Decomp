// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000DC")]
internal sealed class WeaponDecalBatch : IDisposable
{
    [Serializable]
    [Token(Token = "0x20000DD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40006DE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40006DF")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<WeaponDeferredDecal> _003C_003E9__14_0;

        [Token(Token = "0x6000600")]
        [Address(RVA = "0x4AB3210", Offset = "0x4AB1C10", VA = "0x184AB3210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000600 token=0x6000600 RVA=0x4AB3210");
        }

        [Token(Token = "0x6000601")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000601 token=0x6000601 RVA=0x6C2000");
        }

        [Token(Token = "0x6000602")]
        [Address(RVA = "0x4AB32B0", Offset = "0x4AB1CB0", VA = "0x184AB32B0")]
        internal bool _003CFlush_003Eb__14_0(WeaponDeferredDecal decal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000602 token=0x6000602 RVA=0x4AB32B0");
        }
    }

    [Token(Token = "0x40006D9")]
    [FieldOffset(Offset = "0x10")]
    private readonly WeaponDecalList _decals;

    [Token(Token = "0x40006DA")]
    [FieldOffset(Offset = "0x18")]
    private Material _material;

    [Token(Token = "0x40006DB")]
    [FieldOffset(Offset = "0x20")]
    private bool _commandDirty;

    [Token(Token = "0x40006DC")]
    [FieldOffset(Offset = "0x21")]
    private bool _disposed;

    [Token(Token = "0x40006DD")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private int CommandVersion__BackingField;

    [Token(Token = "0x1700029E")]
    public int Count
    {
        [Token(Token = "0x60005F5")]
        [Address(RVA = "0x4AB2830", Offset = "0x4AB1230", VA = "0x184AB2830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F5 token=0x60005F5 RVA=0x4AB2830"); }
    }

    [Token(Token = "0x1700029F")]
    public int CommandVersion
    {
        [Token(Token = "0x60005F6")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060005F6 nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CommandVersion__BackingField;
        }
        [Token(Token = "0x60005F7")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060005F7 nativeRVA=0x871A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.CommandVersion__BackingField = value;
        }
    }

    [Token(Token = "0x60005F8")]
    [Address(RVA = "0x4AB2890", Offset = "0x4AB1290", VA = "0x184AB2890")]
    public WeaponDecalBatch(Material sourceMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F8 token=0x60005F8 RVA=0x4AB2890");
    }

    [Token(Token = "0x60005F9")]
    [Address(RVA = "0x4AB2B30", Offset = "0x4AB1530", VA = "0x184AB2B30")]
    public bool Add(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F9 token=0x60005F9 RVA=0x4AB2B30");
    }

    [Token(Token = "0x60005FA")]
    [Address(RVA = "0x4AB2BB0", Offset = "0x4AB15B0", VA = "0x184AB2BB0")]
    public void Remove(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FA token=0x60005FA RVA=0x4AB2BB0");
    }

    [Token(Token = "0x60005FB")]
    [Address(RVA = "0x4AB2C40", Offset = "0x4AB1640", VA = "0x184AB2C40")]
    public void Changed(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FB token=0x60005FB RVA=0x4AB2C40");
    }

    [Token(Token = "0x60005FC")]
    [Address(RVA = "0x4AB2CA0", Offset = "0x4AB16A0", VA = "0x184AB2CA0")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FC token=0x60005FC RVA=0x4AB2CA0");
    }

    [Token(Token = "0x60005FD")]
    [Address(RVA = "0x4AB2E50", Offset = "0x4AB1850", VA = "0x184AB2E50")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FD token=0x60005FD RVA=0x4AB2E50");
    }

    [Token(Token = "0x60005FE")]
    [Address(RVA = "0x4AB2FB0", Offset = "0x4AB19B0", VA = "0x184AB2FB0")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FE token=0x60005FE RVA=0x4AB2FB0");
    }

    [Token(Token = "0x60005FF")]
    [Address(RVA = "0x4AB30B0", Offset = "0x4AB1AB0", VA = "0x184AB30B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005FF token=0x60005FF RVA=0x4AB30B0");
    }
}
