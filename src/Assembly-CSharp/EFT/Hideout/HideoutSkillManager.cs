// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002547")]
public class HideoutSkillManager
{
    [Serializable]
    [Token(Token = "0x2002548")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D201")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D202")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__9_0;

        [Token(Token = "0x600EA02")]
        [Address(RVA = "0xD1F7B0", Offset = "0xD1E1B0", VA = "0x180D1F7B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA02 token=0x600EA02 RVA=0xD1F7B0");
        }

        [Token(Token = "0x600EA03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA03 token=0x600EA03 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA04")]
        [Address(RVA = "0xD1F850", Offset = "0xD1E250", VA = "0x180D1F850")]
        internal bool _003CCheckBuffsOfSkill_003Eb__9_0(ItemsProducerBase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA04 token=0x600EA04 RVA=0xD1F850");
        }
    }

    [Token(Token = "0x400D1FB")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<AreaData, List<ItemsProducerBase>> _producerToDataLinks;

    [Token(Token = "0x400D1FC")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EAreaType, ResourceConsumer> _resourceConsumers;

    [Token(Token = "0x400D1FD")]
    [FieldOffset(Offset = "0x20")]
    private SkillManager _skillManager;

    [Token(Token = "0x400D1FE")]
    [FieldOffset(Offset = "0x28")]
    private ProductionController _productionController;

    [Token(Token = "0x400D1FF")]
    [FieldOffset(Offset = "0x30")]
    private HideoutRepresentation _hideout;

    [Token(Token = "0x400D200")]
    [FieldOffset(Offset = "0x38")]
    private bool _eliteCrafting;

    [Token(Token = "0x600E9FD")]
    [Address(RVA = "0xD1DD10", Offset = "0xD1C710", VA = "0x180D1DD10")]
    public void Init(Profile profile, HideoutRepresentation hideout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9FD token=0x600E9FD RVA=0xD1DD10");
    }

    [Token(Token = "0x600E9FE")]
    [Address(RVA = "0xD1E290", Offset = "0xD1CC90", VA = "0x180D1E290")]
    public void DeInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9FE token=0x600E9FE RVA=0xD1E290");
    }

    [Token(Token = "0x600E9FF")]
    [Address(RVA = "0xD1E470", Offset = "0xD1CE70", VA = "0x180D1E470")]
    private void OnSkillLevelChangedHandler(BaseSkill baseSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E9FF token=0x600E9FF RVA=0xD1E470");
    }

    [Token(Token = "0x600EA00")]
    [Address(RVA = "0xD1E500", Offset = "0xD1CF00", VA = "0x180D1E500")]
    private void CheckBuffsOfSkill(Skill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA00 token=0x600EA00 RVA=0xD1E500");
    }

    [Token(Token = "0x600EA01")]
    [Address(RVA = "0xD1F650", Offset = "0xD1E050", VA = "0x180D1F650")]
    public HideoutSkillManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA01 token=0x600EA01 RVA=0xD1F650");
    }
}
