// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000E0")]
public sealed class WeaponDecals : IWeaponDecals, IRenderStackObjectHost<WeaponDeferredDecal>, IRenderStackObjectHost, IFeature
{
    [Token(Token = "0x40006E8")]
    [FieldOffset(Offset = "0x10")]
    private readonly WeaponDecalBatch _batch;

    [Token(Token = "0x40006E9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly WeaponDecalsProfile Profile__BackingField;

    [Token(Token = "0x170002A2")]
    public WeaponDecalsProfile Profile
    {
        [Token(Token = "0x6000612")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000612 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170002A3")]
    public int Count
    {
        [Token(Token = "0x6000613")]
        [Address(RVA = "0x4AB4530", Offset = "0x4AB2F30", VA = "0x184AB4530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000613 token=0x6000613 RVA=0x4AB4530"); }
    }

    [Token(Token = "0x170002A4")]
    internal int CommandVersion
    {
        [Token(Token = "0x6000614")]
        [Address(RVA = "0x1B0CF40", Offset = "0x1B0B940", VA = "0x181B0CF40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000614 token=0x6000614 RVA=0x1B0CF40"); }
    }

    [Token(Token = "0x170002A5")]
    internal WeaponDecalBatch Batch
    {
        [Token(Token = "0x6000615")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000615 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._batch;
        }
    }

    [Token(Token = "0x6000616")]
    [Address(RVA = "0x4AB4590", Offset = "0x4AB2F90", VA = "0x184AB4590")]
    public WeaponDecals(WeaponDecalsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000616 token=0x6000616 RVA=0x4AB4590");
    }

    [Token(Token = "0x6000617")]
    [Address(RVA = "0x4AB4870", Offset = "0x4AB3270", VA = "0x184AB4870", Slot = "10")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000617 token=0x6000617 RVA=0x4AB4870");
    }

    [Token(Token = "0x6000618")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000618 token=0x6000618 RVA=0x6C2000");
    }

    [Token(Token = "0x6000619")]
    [Address(RVA = "0x4AB48E0", Offset = "0x4AB32E0", VA = "0x184AB48E0", Slot = "13")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000619 token=0x6000619 RVA=0x4AB48E0");
    }

    [Token(Token = "0x600061A")]
    [Address(RVA = "0x4AB4A50", Offset = "0x4AB3450", VA = "0x184AB4A50", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061A token=0x600061A RVA=0x4AB4A50");
    }

    [Token(Token = "0x600061B")]
    [Address(RVA = "0x4AB4CA0", Offset = "0x4AB36A0", VA = "0x184AB4CA0", Slot = "4")]
    public void Register(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061B token=0x600061B RVA=0x4AB4CA0");
    }

    [Token(Token = "0x600061C")]
    [Address(RVA = "0x4AB4CF0", Offset = "0x4AB36F0", VA = "0x184AB4CF0", Slot = "5")]
    public void Unregister(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061C token=0x600061C RVA=0x4AB4CF0");
    }

    [Token(Token = "0x600061D")]
    [Address(RVA = "0x4AB4D10", Offset = "0x4AB3710", VA = "0x184AB4D10", Slot = "6")]
    public void Changed(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061D token=0x600061D RVA=0x4AB4D10");
    }

    [Token(Token = "0x600061E")]
    [Address(RVA = "0x4AB4DC0", Offset = "0x4AB37C0", VA = "0x184AB4DC0", Slot = "9")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061E token=0x600061E RVA=0x4AB4DC0");
    }
}
