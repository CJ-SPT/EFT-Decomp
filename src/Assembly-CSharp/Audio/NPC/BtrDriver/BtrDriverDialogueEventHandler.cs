// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.Data;
using Audio.QueueSpeakerSystem;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace Audio.NPC.BtrDriver;

[Token(Token = "0x2001114")]
public class BtrDriverDialogueEventHandler : IDialogueEventHandler, IDisposable
{
    [Token(Token = "0x40068C5")]
    [FieldOffset(Offset = "0x10")]
    private readonly IQueueSpeaker _speaker;

    [Token(Token = "0x40068C6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_EventReceived;

    [Token(Token = "0x40068C7")]
    [FieldOffset(Offset = "0x20")]
    private Action _unsubscribeOnDispose;

    [Token(Token = "0x14000133")]
    public event Action EventReceived
    {
        [Token(Token = "0x6007093")]
        [Address(RVA = "0x21C6B80", Offset = "0x21C5580", VA = "0x1821C6B80", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007093 token=0x6007093 RVA=0x21C6B80"); }
        [Token(Token = "0x6007094")]
        [Address(RVA = "0x21C6C70", Offset = "0x21C5670", VA = "0x1821C6C70", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007094 token=0x6007094 RVA=0x21C6C70"); }
    }

    [Token(Token = "0x6007095")]
    [Address(RVA = "0x21C6D60", Offset = "0x21C5760", VA = "0x1821C6D60")]
    public BtrDriverDialogueEventHandler(IQueueSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007095 token=0x6007095 RVA=0x21C6D60");
    }

    [Token(Token = "0x6007096")]
    [Address(RVA = "0x21C6DC0", Offset = "0x21C57C0", VA = "0x1821C6DC0")]
    private void SubscribeToEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007096 token=0x6007096 RVA=0x21C6DC0");
    }

    [Token(Token = "0x6007097")]
    [Address(RVA = "0x21C71A0", Offset = "0x21C5BA0", VA = "0x1821C71A0")]
    private void OnBtrFirstPassengerGoIn(BtrFirstPassengerGoInEvent goInEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007097 token=0x6007097 RVA=0x21C71A0");
    }

    [Token(Token = "0x6007098")]
    [Address(RVA = "0x21C7310", Offset = "0x21C5D10", VA = "0x1821C7310")]
    private void OnBtrReadyToDeparture(BtrReadyToDepartureEvent readyToDepartureEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007098 token=0x6007098 RVA=0x21C7310");
    }

    [Token(Token = "0x6007099")]
    [Address(RVA = "0x21C7320", Offset = "0x21C5D20", VA = "0x1821C7320")]
    private void OnBtrIncomingToDestination(BtrIncomingToDestinationGlobalEvent incomingToDestinationEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007099 token=0x6007099 RVA=0x21C7320");
    }

    [Token(Token = "0x600709A")]
    [Address(RVA = "0x21C74F0", Offset = "0x21C5EF0", VA = "0x1821C74F0")]
    private EBtrDriverPhraseTrigger GetStationTrigger(string point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709A token=0x600709A RVA=0x21C74F0");
    }

    [Token(Token = "0x600709B")]
    [Address(RVA = "0x21C7670", Offset = "0x21C6070", VA = "0x1821C7670")]
    private void HandleReceivedEvent(EBtrDriverPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709B token=0x600709B RVA=0x21C7670");
    }

    [Token(Token = "0x600709C")]
    [Address(RVA = "0x1EA32F0", Offset = "0x1EA1CF0", VA = "0x181EA32F0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709C token=0x600709C RVA=0x1EA32F0");
    }

    [Token(Token = "0x600709D")]
    [Address(RVA = "0x1EA32F0", Offset = "0x1EA1CF0", VA = "0x181EA32F0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600709D token=0x600709D RVA=0x1EA32F0");
    }
}
