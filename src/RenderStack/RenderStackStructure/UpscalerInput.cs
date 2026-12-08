// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure;

[Token(Token = "0x2000021")]
internal static class UpscalerInput
{
    [Token(Token = "0x6000092")]
    [Address(RVA = "0x49F8820", Offset = "0x49F7220", VA = "0x1849F8820")]
    public static void Capture(CommandBuffer commandBuffer, Camera camera, RenderTexture input)
    {
        // Reimplemented token=0x06000092; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        if (!ReferenceEquals(camera.targetTexture, input))
        {
            commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, input);
        }
    }
}
