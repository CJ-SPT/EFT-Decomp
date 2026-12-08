// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace MultiFlare;

[Token(Token = "0x2000F46")]
public class CameraRenderer
{
    [Token(Token = "0x4005F30")]
    [MetadataOffset(Offset = "0x1068EF")]
    private const CameraEvent InjectionEvent = default(CameraEvent);

    [Token(Token = "0x4005F31")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly CommandBuffer CommandBuffer__BackingField;

    [Token(Token = "0x4005F32")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly Camera Camera__BackingField;

    [Token(Token = "0x17000FFD")]
    protected CommandBuffer CommandBuffer
    {
        [Token(Token = "0x600675D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600675D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CommandBuffer__BackingField;
        }
    }

    [Token(Token = "0x17000FFE")]
    public Camera Camera
    {
        [Token(Token = "0x600675E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600675E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
    }

    [Token(Token = "0x600675F")]
    [Address(RVA = "0x20D7060", Offset = "0x20D5A60", VA = "0x1820D7060")]
    public CameraRenderer(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600675F token=0x600675F RVA=0x20D7060");
    }

    [Token(Token = "0x6006760")]
    [Address(RVA = "0x20D7210", Offset = "0x20D5C10", VA = "0x1820D7210")]
    public void ApplyRenderCommands(FlareBatch batch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006760 token=0x6006760 RVA=0x20D7210");
    }

    [Token(Token = "0x6006761")]
    [Address(RVA = "0x20D7360", Offset = "0x20D5D60", VA = "0x1820D7360")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006761 token=0x6006761 RVA=0x20D7360");
    }

    [Token(Token = "0x6006762")]
    [Address(RVA = "0x20D7460", Offset = "0x20D5E60", VA = "0x1820D7460", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006762 token=0x6006762 RVA=0x20D7460");
    }

    [Token(Token = "0x6006763")]
    [Address(RVA = "0x20D7490", Offset = "0x20D5E90", VA = "0x1820D7490", Slot = "4")]
    public virtual void StartRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006763 token=0x6006763 RVA=0x20D7490");
    }
}
