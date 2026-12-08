// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C1")]
[Obfuscation(Exclude = true)]
public sealed class SpectatorBurnEyesScreenUvEvent : SyncEventFromClient
{
    [Token(Token = "0x40105E5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x40105E6")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float Strength__BackingField;

    [Token(Token = "0x40105E7")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Vector2 ScreenUv__BackingField;

    [Token(Token = "0x1700317A")]
    public Vector3 Position
    {
        [Token(Token = "0x60133D4")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D4 token=0x60133D4 RVA=0xBC81E0"); }
        [Token(Token = "0x60133D5")]
        [Address(RVA = "0xEB8E80", Offset = "0xEB7880", VA = "0x180EB8E80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D5 token=0x60133D5 RVA=0xEB8E80"); }
    }

    [Token(Token = "0x1700317B")]
    public float Strength
    {
        [Token(Token = "0x60133D6")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133D6 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Strength__BackingField;
        }
        [Token(Token = "0x60133D7")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060133D7 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Strength__BackingField = value;
        }
    }

    [Token(Token = "0x1700317C")]
    public Vector2 ScreenUv
    {
        [Token(Token = "0x60133D8")]
        [Address(RVA = "0x12244B0", Offset = "0x1222EB0", VA = "0x1812244B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D8 token=0x60133D8 RVA=0x12244B0"); }
        [Token(Token = "0x60133D9")]
        [Address(RVA = "0x12244D0", Offset = "0x1222ED0", VA = "0x1812244D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133D9 token=0x60133D9 RVA=0x12244D0"); }
    }

    [Token(Token = "0x60133DA")]
    [Address(RVA = "0x12244E0", Offset = "0x1222EE0", VA = "0x1812244E0")]
    public void Invoke(Vector3 position, float strength, Vector2 screenUv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133DA token=0x60133DA RVA=0x12244E0");
    }

    [Token(Token = "0x60133DB")]
    [Address(RVA = "0x1224500", Offset = "0x1222F00", VA = "0x181224500", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133DB token=0x60133DB RVA=0x1224500");
    }

    [Token(Token = "0x60133DC")]
    [Address(RVA = "0x1224650", Offset = "0x1223050", VA = "0x181224650", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133DC token=0x60133DC RVA=0x1224650");
    }

    [Token(Token = "0x60133DD")]
    [Address(RVA = "0x1224720", Offset = "0x1223120", VA = "0x181224720", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133DD token=0x60133DD RVA=0x1224720");
    }

    [Token(Token = "0x60133DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorBurnEyesScreenUvEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133DE token=0x60133DE RVA=0x6C2000");
    }
}
