// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001B5")]
public sealed class OutlineRequest : IOutlineRenderer, IDisposable
{
    [Token(Token = "0x4000D29")]
    [FieldOffset(Offset = "0x10")]
    private readonly IOutline _outline;

    [Token(Token = "0x4000D2A")]
    [FieldOffset(Offset = "0x18")]
    private bool _disposed;

    [Token(Token = "0x4000D2B")]
    [FieldOffset(Offset = "0x19")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x4000D2C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private RenderStackStructure.Data.CameraType CameraType__BackingField;

    [Token(Token = "0x4000D2D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private List<Renderer> Team1__BackingField;

    [Token(Token = "0x4000D2E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private List<Renderer> Team2__BackingField;

    [Token(Token = "0x4000D2F")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private List<Renderer> Team3__BackingField;

    [Token(Token = "0x4000D30")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private List<Renderer> Team4__BackingField;

    [Token(Token = "0x4000D31")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Color Color1__BackingField;

    [Token(Token = "0x4000D32")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Color Color2__BackingField;

    [Token(Token = "0x4000D33")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Color Color3__BackingField;

    [Token(Token = "0x4000D34")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Color Color4__BackingField;

    [Token(Token = "0x17000526")]
    public bool Enabled
    {
        [Token(Token = "0x6000C37")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C37 nativeRVA=0x10BAFC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6000C38")]
        [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000C38 nativeRVA=0x8709A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000527")]
    public RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6000C39")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C39 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraType__BackingField;
        }
        [Token(Token = "0x6000C3A")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3A token=0x6000C3A RVA=0x710A20"); }
    }

    [Token(Token = "0x17000528")]
    public List<Renderer> Team1
    {
        [Token(Token = "0x6000C3B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C3B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Team1__BackingField;
        }
        [Token(Token = "0x6000C3C")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "9")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3C token=0x6000C3C RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000529")]
    public List<Renderer> Team2
    {
        [Token(Token = "0x6000C3D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C3D nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Team2__BackingField;
        }
        [Token(Token = "0x6000C3E")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3E token=0x6000C3E RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700052A")]
    public List<Renderer> Team3
    {
        [Token(Token = "0x6000C3F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C3F nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Team3__BackingField;
        }
        [Token(Token = "0x6000C40")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "13")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C40 token=0x6000C40 RVA=0x72C160"); }
    }

    [Token(Token = "0x1700052B")]
    public List<Renderer> Team4
    {
        [Token(Token = "0x6000C41")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C41 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Team4__BackingField;
        }
        [Token(Token = "0x6000C42")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0", Slot = "15")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C42 token=0x6000C42 RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700052C")]
    public Color Color1
    {
        [Token(Token = "0x6000C43")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "16")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C43 token=0x6000C43 RVA=0x1254FC0"); }
        [Token(Token = "0x6000C44")]
        [Address(RVA = "0x1345510", Offset = "0x1343F10", VA = "0x181345510", Slot = "17")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C44 token=0x6000C44 RVA=0x1345510"); }
    }

    [Token(Token = "0x1700052D")]
    public Color Color2
    {
        [Token(Token = "0x6000C45")]
        [Address(RVA = "0x1AAC9C0", Offset = "0x1AAB3C0", VA = "0x181AAC9C0", Slot = "18")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C45 token=0x6000C45 RVA=0x1AAC9C0"); }
        [Token(Token = "0x6000C46")]
        [Address(RVA = "0x1AAC9D0", Offset = "0x1AAB3D0", VA = "0x181AAC9D0", Slot = "19")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C46 token=0x6000C46 RVA=0x1AAC9D0"); }
    }

    [Token(Token = "0x1700052E")]
    public Color Color3
    {
        [Token(Token = "0x6000C47")]
        [Address(RVA = "0x2221380", Offset = "0x221FD80", VA = "0x182221380", Slot = "20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C47 token=0x6000C47 RVA=0x2221380"); }
        [Token(Token = "0x6000C48")]
        [Address(RVA = "0x4B1C200", Offset = "0x4B1AC00", VA = "0x184B1C200", Slot = "21")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C48 token=0x6000C48 RVA=0x4B1C200"); }
    }

    [Token(Token = "0x1700052F")]
    public Color Color4
    {
        [Token(Token = "0x6000C49")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0", Slot = "22")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C49 token=0x6000C49 RVA=0x2057BE0"); }
        [Token(Token = "0x6000C4A")]
        [Address(RVA = "0x4B1C210", Offset = "0x4B1AC10", VA = "0x184B1C210", Slot = "23")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4A token=0x6000C4A RVA=0x4B1C210"); }
    }

    [Token(Token = "0x6000C35")]
    [Address(RVA = "0x4B1BED0", Offset = "0x4B1A8D0", VA = "0x184B1BED0")]
    public OutlineRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C35 token=0x6000C35 RVA=0x4B1BED0");
    }

    [Token(Token = "0x6000C36")]
    [Address(RVA = "0x4B1BF20", Offset = "0x4B1A920", VA = "0x184B1BF20")]
    public OutlineRequest(IOutline outline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C36 token=0x6000C36 RVA=0x4B1BF20");
    }

    [Token(Token = "0x6000C4B")]
    [Address(RVA = "0x4B1C220", Offset = "0x4B1AC20", VA = "0x184B1C220")]
    internal bool CanRender(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4B token=0x6000C4B RVA=0x4B1C220");
    }

    [Token(Token = "0x6000C4C")]
    [Address(RVA = "0x4B1C440", Offset = "0x4B1AE40", VA = "0x184B1C440", Slot = "24")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4C token=0x6000C4C RVA=0x4B1C440");
    }

    [Token(Token = "0x6000C4D")]
    [Address(RVA = "0x4B1C4A0", Offset = "0x4B1AEA0", VA = "0x184B1C4A0")]
    private static bool HasDrawable(List<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4D token=0x6000C4D RVA=0x4B1C4A0");
    }
}
