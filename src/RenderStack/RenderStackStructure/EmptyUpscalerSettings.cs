// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001F")]
[CreateAssetMenu(menuName = "RenderStack/Upscalers/Empty")]
public class EmptyUpscalerSettings : UpscalerSettings
{
    [Token(Token = "0x6000086")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
    public override bool IsSupported()
    {
        // Reimplemented token=0x06000086 nativeRVA=0x746A10.
        // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6000087")]
    [Address(RVA = "0x49F87E0", Offset = "0x49F71E0", VA = "0x1849F87E0", Slot = "5")]
    public override IUpscaler Create(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000087 token=0x6000087 RVA=0x49F87E0");
    }

    [Token(Token = "0x6000088")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public EmptyUpscalerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000088 token=0x6000088 RVA=0x9624C0");
    }
}
