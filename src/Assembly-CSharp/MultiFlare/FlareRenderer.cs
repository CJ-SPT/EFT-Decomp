// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Token(Token = "0x2000F4C")]
public class FlareRenderer : IFlareRenderer
{
    [Serializable]
    [Token(Token = "0x2000F4D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005F5B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005F5C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CameraRenderer, Camera> _003C_003E9__8_0;

        [Token(Token = "0x600678A")]
        [Address(RVA = "0x20DA7A0", Offset = "0x20D91A0", VA = "0x1820DA7A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600678A token=0x600678A RVA=0x20DA7A0");
        }

        [Token(Token = "0x600678B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600678B token=0x600678B RVA=0x6C2000");
        }

        [Token(Token = "0x600678C")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal Camera _003CGetCameras_003Eb__8_0(CameraRenderer renderer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600678C token=0x600678C RVA=0xAD7900");
        }
    }

    [Token(Token = "0x2000F4E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4005F5D")]
        [FieldOffset(Offset = "0x10")]
        public Camera camera;

        [Token(Token = "0x600678D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600678D token=0x600678D RVA=0x6C2000");
        }

        [Token(Token = "0x600678E")]
        [Address(RVA = "0x20DA840", Offset = "0x20D9240", VA = "0x1820DA840")]
        internal bool _003CRemoveCamera_003Eb__0(CameraRenderer cameraRenderer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600678E token=0x600678E RVA=0x20DA840");
        }
    }

    [Token(Token = "0x4005F56")]
    private const string OverDrawModeKeyword = "OVERDRAW_MODE";

    [Token(Token = "0x4005F57")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<CameraRenderer> _cameraRenderers;

    [Token(Token = "0x4005F58")]
    [FieldOffset(Offset = "0x18")]
    private readonly BatchCollection _batches;

    [Token(Token = "0x4005F59")]
    [FieldOffset(Offset = "0x20")]
    private readonly LightStorage _lightStorage;

    [Token(Token = "0x4005F5A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsRendering__BackingField;

    [Token(Token = "0x17001006")]
    public bool IsRendering
    {
        [Token(Token = "0x6006778")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006778 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRendering__BackingField;
        }
        [Token(Token = "0x6006779")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006779 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRendering__BackingField = value;
        }
    }

    [Token(Token = "0x17001007")]
    public bool IsDebugModeEnabled
    {
        [Token(Token = "0x600677C")]
        [Address(RVA = "0x20D8C60", Offset = "0x20D7660", VA = "0x1820D8C60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677C token=0x600677C RVA=0x20D8C60"); }
        [Token(Token = "0x600677D")]
        [Address(RVA = "0x20D8CA0", Offset = "0x20D76A0", VA = "0x1820D8CA0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677D token=0x600677D RVA=0x20D8CA0"); }
    }

    [Token(Token = "0x600677A")]
    [Address(RVA = "0x20D8AF0", Offset = "0x20D74F0", VA = "0x1820D8AF0", Slot = "6")]
    public IEnumerable<Camera> GetCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677A token=0x600677A RVA=0x20D8AF0");
    }

    [Token(Token = "0x600677B")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
    public IEnumerable<IFlareBatch> GetBatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677B token=0x600677B RVA=0x765DD0");
    }

    [Token(Token = "0x600677E")]
    [Address(RVA = "0x20D8CF0", Offset = "0x20D76F0", VA = "0x1820D8CF0")]
    public FlareRenderer(LightStorage lightStorage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677E token=0x600677E RVA=0x20D8CF0");
    }

    [Token(Token = "0x600677F")]
    [Address(RVA = "0x20D8EB0", Offset = "0x20D78B0", VA = "0x1820D8EB0")]
    public void RegisterBatch(FlareType flareType, FlareBatch batch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600677F token=0x600677F RVA=0x20D8EB0");
    }

    [Token(Token = "0x6006780")]
    [Address(RVA = "0x20D8F90", Offset = "0x20D7990", VA = "0x1820D8F90")]
    public void AddFlare(int lightIndex, FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006780 token=0x6006780 RVA=0x20D8F90");
    }

    [Token(Token = "0x6006781")]
    [Address(RVA = "0x20D91B0", Offset = "0x20D7BB0", VA = "0x1820D91B0")]
    public void RemoveFlare(int lightIndex, int replacedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006781 token=0x6006781 RVA=0x20D91B0");
    }

    [Token(Token = "0x6006782")]
    [Address(RVA = "0x20D9480", Offset = "0x20D7E80", VA = "0x1820D9480")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006782 token=0x6006782 RVA=0x20D9480");
    }

    [Token(Token = "0x6006783")]
    [Address(RVA = "0x20D98E0", Offset = "0x20D82E0", VA = "0x1820D98E0")]
    public void AddCamera(CameraRenderer camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006783 token=0x6006783 RVA=0x20D98E0");
    }

    [Token(Token = "0x6006784")]
    [Address(RVA = "0x20D9950", Offset = "0x20D8350", VA = "0x1820D9950")]
    public void RemoveCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006784 token=0x6006784 RVA=0x20D9950");
    }

    [Token(Token = "0x6006785")]
    [Address(RVA = "0x20D9AB0", Offset = "0x20D84B0", VA = "0x1820D9AB0")]
    public void ClearCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006785 token=0x6006785 RVA=0x20D9AB0");
    }

    [Token(Token = "0x6006786")]
    [Address(RVA = "0x20D9C30", Offset = "0x20D8630", VA = "0x1820D9C30")]
    public void StartRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006786 token=0x6006786 RVA=0x20D9C30");
    }

    [Token(Token = "0x6006787")]
    [Address(RVA = "0x20DA040", Offset = "0x20D8A40", VA = "0x1820DA040")]
    public void CompleteRendering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006787 token=0x6006787 RVA=0x20DA040");
    }

    [Token(Token = "0x6006788")]
    [Address(RVA = "0x20DA280", Offset = "0x20D8C80", VA = "0x1820DA280")]
    public void RenderInstantBatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006788 token=0x6006788 RVA=0x20DA280");
    }

    [Token(Token = "0x6006789")]
    [Address(RVA = "0x20DA570", Offset = "0x20D8F70", VA = "0x1820DA570")]
    private void ApplyRenderCommands(IReadOnlyList<FlareBatch> batches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006789 token=0x6006789 RVA=0x20DA570");
    }
}
