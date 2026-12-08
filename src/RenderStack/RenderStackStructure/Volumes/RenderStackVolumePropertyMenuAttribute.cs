// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000231")]
[AttributeUsage(AttributeTargets.Class)]
public sealed class RenderStackVolumePropertyMenuAttribute : Attribute
{
    [Token(Token = "0x4000F60")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly string Path__BackingField;

    [Token(Token = "0x1700065C")]
    public string Path
    {
        [Token(Token = "0x6000F64")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F64 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Path__BackingField;
        }
    }

    [Token(Token = "0x6000F65")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public RenderStackVolumePropertyMenuAttribute(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F65 token=0x6000F65 RVA=0x700780");
    }
}
