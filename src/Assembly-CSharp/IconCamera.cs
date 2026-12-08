// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BE7")]
public class IconCamera
{
    [Serializable]
    [Token(Token = "0x2000BE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004753")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004754")]
        [FieldOffset(Offset = "0x8")]
        public static Action<Light> _003C_003E9__9_0;

        [Token(Token = "0x6005494")]
        [Address(RVA = "0x1ECE870", Offset = "0x1ECD270", VA = "0x181ECE870")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005494 token=0x6005494 RVA=0x1ECE870");
        }

        [Token(Token = "0x6005495")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005495 token=0x6005495 RVA=0x6C2000");
        }

        [Token(Token = "0x6005496")]
        [Address(RVA = "0x1ECE910", Offset = "0x1ECD310", VA = "0x181ECE910")]
        internal void _003CRender_003Eb__9_0(Light light)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005496 token=0x6005496 RVA=0x1ECE910");
        }
    }

    [Token(Token = "0x400474E")]
    private const string ICON_RENDERING_KEY = "ICON_RENDERING_ON";

    [Token(Token = "0x400474F")]
    private const int TEXTURE_UPSCALE = 2;

    [Token(Token = "0x4004750")]
    [FieldOffset(Offset = "0x10")]
    private readonly IconShadow _iconShadow;

    [Token(Token = "0x4004751")]
    [FieldOffset(Offset = "0x18")]
    private readonly Light[] _cameraLights;

    [Token(Token = "0x4004752")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Camera CameraObject__BackingField;

    [Token(Token = "0x17000D0D")]
    public Camera CameraObject
    {
        [Token(Token = "0x600548F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600548F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraObject__BackingField;
        }
    }

    [Token(Token = "0x6005490")]
    [Address(RVA = "0x1ECD8A0", Offset = "0x1ECC2A0", VA = "0x181ECD8A0")]
    public IconCamera(Camera prefab, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005490 token=0x6005490 RVA=0x1ECD8A0");
    }

    [Token(Token = "0x6005491")]
    [Address(RVA = "0x1ECDD20", Offset = "0x1ECC720", VA = "0x181ECDD20")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005491 token=0x6005491 RVA=0x1ECDD20");
    }

    [Token(Token = "0x6005492")]
    [Address(RVA = "0x1ECDDC0", Offset = "0x1ECC7C0", VA = "0x181ECDDC0")]
    public Texture2D Render(in IntVec2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005492 token=0x6005492 RVA=0x1ECDDC0");
    }

    [Token(Token = "0x6005493")]
    [Address(RVA = "0x1ECE4E0", Offset = "0x1ECCEE0", VA = "0x181ECE4E0")]
    private Texture2D CopyRenderTextureToTexture(RenderTexture renderTexture, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005493 token=0x6005493 RVA=0x1ECE4E0");
    }
}
