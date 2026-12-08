// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Water;

[Token(Token = "0x200222B")]
public class UnderwaterRenderer : IWaterRenderer, IWaterDrawingResults
{
    [Token(Token = "0x400C49A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Vector3[] _frustumCorners;

    [Token(Token = "0x400C49B")]
    [FieldOffset(Offset = "0x18")]
    private readonly WaterProperties _properties;

    [Token(Token = "0x400C49C")]
    [FieldOffset(Offset = "0x20")]
    private Matrix4x4 _frustumCornersArray;

    [Token(Token = "0x400C49D")]
    [FieldOffset(Offset = "0x60")]
    private IReadOnlyList<WaterDrawingResults> _drawingResults;

    [Token(Token = "0x400C49E")]
    [FieldOffset(Offset = "0x68")]
    private int _lastBlurIteration;

    [Token(Token = "0x400C49F")]
    [FieldOffset(Offset = "0x70")]
    private int[] _downsampleTextureIds;

    [Token(Token = "0x400C4A0")]
    [FieldOffset(Offset = "0x78")]
    private int[] _upsampleTextureIds;

    [Token(Token = "0x17001F80")]
    public bool Enabled
    {
        [Token(Token = "0x600DBF7")]
        [Address(RVA = "0xBF46E0", Offset = "0xBF30E0", VA = "0x180BF46E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF7 token=0x600DBF7 RVA=0xBF46E0"); }
    }

    [Token(Token = "0x600DBF8")]
    [Address(RVA = "0xBF4700", Offset = "0xBF3100", VA = "0x180BF4700")]
    public UnderwaterRenderer(WaterProperties properties)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF8 token=0x600DBF8 RVA=0xBF4700");
    }

    [Token(Token = "0x600DBF9")]
    [Address(RVA = "0xBF4850", Offset = "0xBF3250", VA = "0x180BF4850", Slot = "5")]
    public void Render(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBF9 token=0x600DBF9 RVA=0xBF4850");
    }

    [Token(Token = "0x600DBFA")]
    [Address(RVA = "0xBF4B60", Offset = "0xBF3560", VA = "0x180BF4B60")]
    public void Configure(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFA token=0x600DBFA RVA=0xBF4B60");
    }

    [Token(Token = "0x600DBFB")]
    [Address(RVA = "0xBF4BC0", Offset = "0xBF35C0", VA = "0x180BF4BC0", Slot = "6")]
    public void Cleanup(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFB token=0x600DBFB RVA=0xBF4BC0");
    }

    [Token(Token = "0x600DBFC")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0", Slot = "7")]
    public void SetDrawingResults(IReadOnlyList<WaterDrawingResults> results)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFC token=0x600DBFC RVA=0x7227D0");
    }

    [Token(Token = "0x600DBFD")]
    [Address(RVA = "0xBF4D60", Offset = "0xBF3760", VA = "0x180BF4D60")]
    private void Update(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFD token=0x600DBFD RVA=0xBF4D60");
    }

    [Token(Token = "0x600DBFE")]
    [Address(RVA = "0xBF4EB0", Offset = "0xBF38B0", VA = "0x180BF4EB0")]
    private void UpdateUnderwaterGeneral(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFE token=0x600DBFE RVA=0xBF4EB0");
    }

    [Token(Token = "0x600DBFF")]
    [Address(RVA = "0xBF4FA0", Offset = "0xBF39A0", VA = "0x180BF4FA0")]
    private void UpdateUnderwaterColor(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBFF token=0x600DBFF RVA=0xBF4FA0");
    }

    [Token(Token = "0x600DC00")]
    [Address(RVA = "0xBF5350", Offset = "0xBF3D50", VA = "0x180BF5350")]
    private void UpdateUnderwaterDepth(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC00 token=0x600DC00 RVA=0xBF5350");
    }

    [Token(Token = "0x600DC01")]
    [Address(RVA = "0xBF5800", Offset = "0xBF4200", VA = "0x180BF5800")]
    private void UpdateUnderwaterScattering(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC01 token=0x600DC01 RVA=0xBF5800");
    }

    [Token(Token = "0x600DC02")]
    [Address(RVA = "0xBF5AE0", Offset = "0xBF44E0", VA = "0x180BF5AE0")]
    private void UpdateUnderwaterAbsorption(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC02 token=0x600DC02 RVA=0xBF5AE0");
    }

    [Token(Token = "0x600DC03")]
    [Address(RVA = "0xBF5E10", Offset = "0xBF4810", VA = "0x180BF5E10")]
    private void UpdateUnderwaterRefraction(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC03 token=0x600DC03 RVA=0xBF5E10");
    }

    [Token(Token = "0x600DC04")]
    [Address(RVA = "0xBF6000", Offset = "0xBF4A00", VA = "0x180BF6000")]
    private void UnderwaterFog(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC04 token=0x600DC04 RVA=0xBF6000");
    }

    [Token(Token = "0x600DC05")]
    [Address(RVA = "0xBF62E0", Offset = "0xBF4CE0", VA = "0x180BF62E0")]
    private void RenderMask(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC05 token=0x600DC05 RVA=0xBF62E0");
    }

    [Token(Token = "0x600DC06")]
    [Address(RVA = "0xBF69B0", Offset = "0xBF53B0", VA = "0x180BF69B0")]
    private void SetupCameraColorTarget(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC06 token=0x600DC06 RVA=0xBF69B0");
    }

    [Token(Token = "0x600DC07")]
    [Address(RVA = "0xBF6C00", Offset = "0xBF5600", VA = "0x180BF6C00")]
    private void EnsureBlurIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC07 token=0x600DC07 RVA=0xBF6C00");
    }

    [Token(Token = "0x600DC08")]
    [Address(RVA = "0xBF6F20", Offset = "0xBF5920", VA = "0x180BF6F20")]
    private void BlurCameraColorTarget(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC08 token=0x600DC08 RVA=0xBF6F20");
    }

    [Token(Token = "0x600DC09")]
    [Address(RVA = "0xBF7CD0", Offset = "0xBF66D0", VA = "0x180BF7CD0")]
    private void SetupMatrix(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC09 token=0x600DC09 RVA=0xBF7CD0");
    }

    [Token(Token = "0x600DC0A")]
    [Address(RVA = "0xBF80B0", Offset = "0xBF6AB0", VA = "0x180BF80B0")]
    private void SetupFrustum(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC0A token=0x600DC0A RVA=0xBF80B0");
    }
}
