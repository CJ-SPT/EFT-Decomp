// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CD")]
public class FeatureContext
{
    [Token(Token = "0x4001900")]
    [FieldOffset(Offset = "0x10")]
    private readonly IPresenter _presenter;

    [Token(Token = "0x4001901")]
    [FieldOffset(Offset = "0x18")]
    private readonly RenderOrderManager _renderOrderManager;

    [Token(Token = "0x4001902")]
    [FieldOffset(Offset = "0x20")]
    private IUpscaler _upscaler;

    [Token(Token = "0x4001903")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly TargetPool TargetPool__BackingField;

    [Token(Token = "0x4001904")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly CameraConstantBuffer CameraData__BackingField;

    [Token(Token = "0x4001905")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Camera Camera__BackingField;

    [Token(Token = "0x4001906")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly RenderStackStructure.Data.CameraType CameraType__BackingField;

    [Token(Token = "0x4001907")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly string CameraName__BackingField;

    [Token(Token = "0x4001908")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly RenderTextureFormat TargetFormat__BackingField;

    [Token(Token = "0x17000941")]
    public TargetPool TargetPool
    {
        [Token(Token = "0x60019A4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.TargetPool__BackingField;
        }
    }

    [Token(Token = "0x17000942")]
    public CameraConstantBuffer CameraData
    {
        [Token(Token = "0x60019A5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A5 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraData__BackingField;
        }
    }

    [Token(Token = "0x17000943")]
    public Camera Camera
    {
        [Token(Token = "0x60019A6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A6 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
    }

    [Token(Token = "0x17000944")]
    public RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x60019A7")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A7 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraType__BackingField;
        }
    }

    [Token(Token = "0x17000945")]
    public string CameraName
    {
        [Token(Token = "0x60019A8")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A8 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraName__BackingField;
        }
    }

    [Token(Token = "0x17000946")]
    public RenderTextureFormat TargetFormat
    {
        [Token(Token = "0x60019A9")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019A9 nativeRVA=0x73EC80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.TargetFormat__BackingField;
        }
    }

    [Token(Token = "0x17000947")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x60019AA")]
        [Address(RVA = "0x4A87840", Offset = "0x4A86240", VA = "0x184A87840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AA token=0x60019AA RVA=0x4A87840"); }
    }

    [Token(Token = "0x60019AB")]
    [Address(RVA = "0x4A87890", Offset = "0x4A86290", VA = "0x184A87890")]
    public FeatureContext(CameraInfo cameraInfo, RenderOrderProfile orderProfile, CameraOutputSettings outputSettings, IPresenter presenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AB token=0x60019AB RVA=0x4A87890");
    }

    [Token(Token = "0x60019AC")]
    [Address(RVA = "0x4A87FF0", Offset = "0x4A869F0", VA = "0x184A87FF0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AC token=0x60019AC RVA=0x4A87FF0");
    }

    [Token(Token = "0x60019AD")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AD token=0x60019AD RVA=0x710A20");
    }

    [Token(Token = "0x60019AE")]
    [Address(RVA = "0x4A880E0", Offset = "0x4A86AE0", VA = "0x184A880E0")]
    public void ApplySettings(CameraOutputSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AE token=0x60019AE RVA=0x4A880E0");
    }

    [Token(Token = "0x60019AF")]
    [Address(RVA = "0x4A881A0", Offset = "0x4A86BA0", VA = "0x184A881A0")]
    public void PrepareRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AF token=0x60019AF RVA=0x4A881A0");
    }

    [Token(Token = "0x60019B0")]
    [Address(RVA = "0x4A881C0", Offset = "0x4A86BC0", VA = "0x184A881C0")]
    public void AddCommandBuffer(InjectionPoint point, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B0 token=0x60019B0 RVA=0x4A881C0");
    }

    [Token(Token = "0x60019B1")]
    [Address(RVA = "0x4A882A0", Offset = "0x4A86CA0", VA = "0x184A882A0")]
    public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B1 token=0x60019B1 RVA=0x4A882A0");
    }

    [Token(Token = "0x60019B2")]
    [Address(RVA = "0x4A88340", Offset = "0x4A86D40", VA = "0x184A88340")]
    public RenderTargetIdentifier GetCurrentActive(InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B2 token=0x60019B2 RVA=0x4A88340");
    }

    [Token(Token = "0x60019B3")]
    [Address(RVA = "0x4A884B0", Offset = "0x4A86EB0", VA = "0x184A884B0")]
    public RenderTargetIdentifier GetCameraTarget(InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B3 token=0x60019B3 RVA=0x4A884B0");
    }

    [Token(Token = "0x60019B4")]
    [Address(RVA = "0x4A88620", Offset = "0x4A87020", VA = "0x184A88620")]
    public Vector2Int GetInputSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B4 token=0x60019B4 RVA=0x4A88620");
    }

    [Token(Token = "0x60019B5")]
    [Address(RVA = "0x4A88710", Offset = "0x4A87110", VA = "0x184A88710")]
    public Vector2Int GetOutputSize(InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B5 token=0x60019B5 RVA=0x4A88710");
    }

    [Token(Token = "0x60019B6")]
    [Address(RVA = "0x4A88830", Offset = "0x4A87230", VA = "0x184A88830")]
    public void GetTargetsInfo(
        InjectionPoint point,
        out RenderTargetIdentifier source,
        out RenderTargetIdentifier destination,
        out RenderTextureDescriptor descriptor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B6 token=0x60019B6 RVA=0x4A88830");
    }

    [Token(Token = "0x60019B7")]
    [Address(RVA = "0x4A88900", Offset = "0x4A87300", VA = "0x184A88900")]
    public RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B7 token=0x60019B7 RVA=0x4A88900");
    }

    [Token(Token = "0x60019B8")]
    [Address(RVA = "0x4A88CC0", Offset = "0x4A876C0", VA = "0x184A88CC0")]
    private RenderTextureDescriptor GetTargetDescriptor(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B8 token=0x60019B8 RVA=0x4A88CC0");
    }

    [Token(Token = "0x60019B9")]
    [Address(RVA = "0x4A88E40", Offset = "0x4A87840", VA = "0x184A88E40")]
    private RenderTextureDescriptor GetTargetDescriptor(int width, int height, int depthBits = 24)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B9 token=0x60019B9 RVA=0x4A88E40");
    }
}
