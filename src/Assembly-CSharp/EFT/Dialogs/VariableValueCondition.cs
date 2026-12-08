// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003431")]
public sealed class VariableValueCondition : DialogCondition
{
    [Token(Token = "0x4010AFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Variable__BackingField;

    [Token(Token = "0x4010AFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Value__BackingField;

    [Token(Token = "0x4010AFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private ECompareMethod Comparator__BackingField;

    [Token(Token = "0x170033E2")]
    [JsonProperty("variableId")]
    public MongoID Variable
    {
        [Token(Token = "0x6013CCB")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CCB token=0x6013CCB RVA=0x7FA000"); }
        [Token(Token = "0x6013CCC")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CCC token=0x6013CCC RVA=0x7FA020"); }
    }

    [Token(Token = "0x170033E3")]
    [JsonProperty("value")]
    public int Value
    {
        [Token(Token = "0x6013CCD")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CCD nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6013CCE")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CCE nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x170033E4")]
    [JsonProperty("operator")]
    public ECompareMethod Comparator
    {
        [Token(Token = "0x6013CCF")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CCF nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Comparator__BackingField;
        }
        [Token(Token = "0x6013CD0")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CD0 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Comparator__BackingField = value;
        }
    }

    [Token(Token = "0x170033E5")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013CD1")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD1 token=0x6013CD1 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6013CC9")]
    [Address(RVA = "0x129A3C0", Offset = "0x1298DC0", VA = "0x18129A3C0")]
    public VariableValueCondition(MongoID variable, int value, [Optional] [MetadataOffset(Offset = "0x1100B4")] ECompareMethod comparator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CC9 token=0x6013CC9 RVA=0x129A3C0");
    }

    [Token(Token = "0x6013CCA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VariableValueCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CCA token=0x6013CCA RVA=0x6C2000");
    }

    [Token(Token = "0x6013CD2")]
    [Address(RVA = "0x129D720", Offset = "0x129C120", VA = "0x18129D720", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD2 token=0x6013CD2 RVA=0x129D720");
    }

    [Token(Token = "0x6013CD3")]
    [Address(RVA = "0x129D830", Offset = "0x129C230", VA = "0x18129D830", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD3 token=0x6013CD3 RVA=0x129D830");
    }
}
