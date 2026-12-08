// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SpeedTree;

[Token(Token = "0x2002735")]
public class SpeedTreeWindStatistic : MonoBehaviour
{
    [Token(Token = "0x400DB3E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private TreeWind.BaseTreeData BaseMinWindData__BackingField;

    [Token(Token = "0x400DB3F")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private TreeWind.BaseTreeData BaseMaxWindData__BackingField;

    [Token(Token = "0x400DB40")]
    [FieldOffset(Offset = "0x1E0")]
    [CompilerGenerated]
    private TreeWind.FactorTreeData MinWindData__BackingField;

    [Token(Token = "0x400DB41")]
    [FieldOffset(Offset = "0x270")]
    [CompilerGenerated]
    private TreeWind.FactorTreeData MaxWindData__BackingField;

    [Token(Token = "0x400DB42")]
    [FieldOffset(Offset = "0x300")]
    private List<Vector4> _ST_WindVector;

    [Token(Token = "0x400DB43")]
    [FieldOffset(Offset = "0x308")]
    private List<Vector4> _ST_WindGlobal;

    [Token(Token = "0x400DB44")]
    [FieldOffset(Offset = "0x310")]
    private List<Vector4> _ST_WindBranch;

    [Token(Token = "0x400DB45")]
    [FieldOffset(Offset = "0x318")]
    private List<Vector4> _ST_WindBranchTwitch;

    [Token(Token = "0x400DB46")]
    [FieldOffset(Offset = "0x320")]
    private List<Vector4> _ST_WindBranchWhip;

    [Token(Token = "0x400DB47")]
    [FieldOffset(Offset = "0x328")]
    private List<Vector4> _ST_WindBranchAnchor;

    [Token(Token = "0x400DB48")]
    [FieldOffset(Offset = "0x330")]
    private List<Vector4> _ST_WindBranchAdherences;

    [Token(Token = "0x400DB49")]
    [FieldOffset(Offset = "0x338")]
    private List<Vector4> _ST_WindTurbulences;

    [Token(Token = "0x400DB4A")]
    [FieldOffset(Offset = "0x340")]
    private List<Vector4> _ST_WindLeaf1Ripple;

    [Token(Token = "0x400DB4B")]
    [FieldOffset(Offset = "0x348")]
    private List<Vector4> _ST_WindLeaf1Tumble;

    [Token(Token = "0x400DB4C")]
    [FieldOffset(Offset = "0x350")]
    private List<Vector4> _ST_WindLeaf1Twitch;

    [Token(Token = "0x400DB4D")]
    [FieldOffset(Offset = "0x358")]
    private List<Vector4> _ST_WindLeaf2Ripple;

    [Token(Token = "0x400DB4E")]
    [FieldOffset(Offset = "0x360")]
    private List<Vector4> _ST_WindLeaf2Tumble;

    [Token(Token = "0x400DB4F")]
    [FieldOffset(Offset = "0x368")]
    private List<Vector4> _ST_WindLeaf2Twitch;

    [Token(Token = "0x400DB50")]
    [FieldOffset(Offset = "0x370")]
    private List<Vector4> _ST_WindFrondRipple;

    [Token(Token = "0x400DB51")]
    [FieldOffset(Offset = "0x378")]
    private List<float> Times;

    [Token(Token = "0x400DB52")]
    [FieldOffset(Offset = "0x380")]
    private MaterialPropertyBlock mpb;

    [Token(Token = "0x400DB53")]
    [FieldOffset(Offset = "0x388")]
    private Renderer render;

    [Token(Token = "0x1700234B")]
    public TreeWind.BaseTreeData BaseMinWindData
    {
        [Token(Token = "0x600F4BF")]
        [Address(RVA = "0xE0B340", Offset = "0xE09D40", VA = "0x180E0B340")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4BF token=0x600F4BF RVA=0xE0B340"); }
        [Token(Token = "0x600F4C0")]
        [Address(RVA = "0xE0B3D0", Offset = "0xE09DD0", VA = "0x180E0B3D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C0 token=0x600F4C0 RVA=0xE0B3D0"); }
    }

    [Token(Token = "0x1700234C")]
    public TreeWind.BaseTreeData BaseMaxWindData
    {
        [Token(Token = "0x600F4C1")]
        [Address(RVA = "0xE0B450", Offset = "0xE09E50", VA = "0x180E0B450")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C1 token=0x600F4C1 RVA=0xE0B450"); }
        [Token(Token = "0x600F4C2")]
        [Address(RVA = "0xE0B4E0", Offset = "0xE09EE0", VA = "0x180E0B4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C2 token=0x600F4C2 RVA=0xE0B4E0"); }
    }

    [Token(Token = "0x1700234D")]
    public TreeWind.FactorTreeData MinWindData
    {
        [Token(Token = "0x600F4C3")]
        [Address(RVA = "0xE0B560", Offset = "0xE09F60", VA = "0x180E0B560")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C3 token=0x600F4C3 RVA=0xE0B560"); }
        [Token(Token = "0x600F4C4")]
        [Address(RVA = "0xE0B5D0", Offset = "0xE09FD0", VA = "0x180E0B5D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C4 token=0x600F4C4 RVA=0xE0B5D0"); }
    }

    [Token(Token = "0x1700234E")]
    public TreeWind.FactorTreeData MaxWindData
    {
        [Token(Token = "0x600F4C5")]
        [Address(RVA = "0xE0B640", Offset = "0xE0A040", VA = "0x180E0B640")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C5 token=0x600F4C5 RVA=0xE0B640"); }
        [Token(Token = "0x600F4C6")]
        [Address(RVA = "0xE0B6B0", Offset = "0xE0A0B0", VA = "0x180E0B6B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C6 token=0x600F4C6 RVA=0xE0B6B0"); }
    }

    [Token(Token = "0x600F4C7")]
    [Address(RVA = "0xE0B720", Offset = "0xE0A120", VA = "0x180E0B720")]
    public void RecordTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C7 token=0x600F4C7 RVA=0xE0B720");
    }

    [Token(Token = "0x600F4C8")]
    [Address(RVA = "0xE0B960", Offset = "0xE0A360", VA = "0x180E0B960")]
    public void SaveAsMinWindData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C8 token=0x600F4C8 RVA=0xE0B960");
    }

    [Token(Token = "0x600F4C9")]
    [Address(RVA = "0xE0BB30", Offset = "0xE0A530", VA = "0x180E0BB30")]
    public void SaveAsMaxWindData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4C9 token=0x600F4C9 RVA=0xE0BB30");
    }

    [Token(Token = "0x600F4CA")]
    [Address(RVA = "0xE0BD00", Offset = "0xE0A700", VA = "0x180E0BD00")]
    private TreeWind.BaseTreeData GetBaseTreeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CA token=0x600F4CA RVA=0xE0BD00");
    }

    [Token(Token = "0x600F4CB")]
    [Address(RVA = "0xE0C020", Offset = "0xE0AA20", VA = "0x180E0C020")]
    private TreeWind.FactorTreeData GetDynamicWindData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CB token=0x600F4CB RVA=0xE0C020");
    }

    [Token(Token = "0x600F4CC")]
    [Address(RVA = "0xE0C610", Offset = "0xE0B010", VA = "0x180E0C610")]
    private void ExtractParamsTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CC token=0x600F4CC RVA=0xE0C610");
    }

    [Token(Token = "0x600F4CD")]
    [Address(RVA = "0xE0D5B0", Offset = "0xE0BFB0", VA = "0x180E0D5B0")]
    public void ExportToFile(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CD token=0x600F4CD RVA=0xE0D5B0");
    }

    [Token(Token = "0x600F4CE")]
    [Address(RVA = "0xE0E540", Offset = "0xE0CF40", VA = "0x180E0E540")]
    private void WriteData(StreamWriter writer, List<Vector4> data, string varName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CE token=0x600F4CE RVA=0xE0E540");
    }

    [Token(Token = "0x600F4CF")]
    [Address(RVA = "0xE0EC20", Offset = "0xE0D620", VA = "0x180E0EC20")]
    private void FixNanData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4CF token=0x600F4CF RVA=0xE0EC20");
    }

    [Token(Token = "0x600F4D0")]
    [Address(RVA = "0xE0F4D0", Offset = "0xE0DED0", VA = "0x180E0F4D0")]
    private Vector4 FixNanVector(Vector4 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4D0 token=0x600F4D0 RVA=0xE0F4D0");
    }

    [Token(Token = "0x600F4D1")]
    [Address(RVA = "0xE0F610", Offset = "0xE0E010", VA = "0x180E0F610")]
    public void ClearStatisticData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4D1 token=0x600F4D1 RVA=0xE0F610");
    }

    [Token(Token = "0x600F4D2")]
    [Address(RVA = "0xE0F790", Offset = "0xE0E190", VA = "0x180E0F790")]
    public SpeedTreeWindStatistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4D2 token=0x600F4D2 RVA=0xE0F790");
    }
}
