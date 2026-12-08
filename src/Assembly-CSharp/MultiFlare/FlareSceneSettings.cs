// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.CameraControl;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Token(Token = "0x2000F5B")]
[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
public class FlareSceneSettings : MonoBehaviour
{
    [Token(Token = "0x2000F5C")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4005F87")]
        [FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__OnOpticEnabled;

        [Token(Token = "0x4005F88")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__OnOpticDisabled;
    }

    [Token(Token = "0x2000F5D")]
    [CompilerGenerated]
    private sealed class _003CStart_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005F89")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005F8A")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005F8B")]
        [FieldOffset(Offset = "0x20")]
        public FlareSceneSettings _003C_003E4__this;

        [Token(Token = "0x4005F8C")]
        [FieldOffset(Offset = "0x28")]
        private WaitForSeconds _003Cwaiter_003E5__2;

        [Token(Token = "0x1700101A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60067E6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E6 token=0x60067E6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700101B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60067E8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E8 token=0x60067E8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60067E3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStart_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E3 token=0x60067E3 RVA=0x6C2010");
        }

        [Token(Token = "0x60067E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E4 token=0x60067E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60067E5")]
        [Address(RVA = "0x20DF860", Offset = "0x20DE260", VA = "0x1820DF860", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E5 token=0x60067E5 RVA=0x20DF860");
        }

        [Token(Token = "0x60067E7")]
        [Address(RVA = "0x20E00D0", Offset = "0x20DEAD0", VA = "0x1820E00D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E7 token=0x60067E7 RVA=0x20E00D0");
        }
    }

    [Token(Token = "0x4005F83")]
    [FieldOffset(Offset = "0x20")]
    private FlareBlindnessController _blindnessController;

    [Token(Token = "0x4005F84")]
    [FieldOffset(Offset = "0x28")]
    private Action _unsubscribeFromReconnect;

    [Token(Token = "0x4005F85")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private FlareSettings _settings;

    [Token(Token = "0x4005F86")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _waiter;

    [Token(Token = "0x17001019")]
    public FlareSettings Settings
    {
        [Token(Token = "0x60067CF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060067CF nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x60067D0")]
    [Address(RVA = "0x20DD9F0", Offset = "0x20DC3F0", VA = "0x1820DD9F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D0 token=0x60067D0 RVA=0x20DD9F0");
    }

    [Token(Token = "0x60067D1")]
    [Address(RVA = "0x20DDA20", Offset = "0x20DC420", VA = "0x1820DDA20")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D1 token=0x60067D1 RVA=0x20DDA20");
    }

    [Token(Token = "0x60067D2")]
    [Address(RVA = "0x20DDAA0", Offset = "0x20DC4A0", VA = "0x1820DDAA0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D2 token=0x60067D2 RVA=0x20DDAA0");
    }

    [Token(Token = "0x60067D3")]
    [Address(RVA = "0x20DDB20", Offset = "0x20DC520", VA = "0x1820DDB20")]
    [IteratorStateMachine(typeof(_003CStart_003Ed__9))]
    private IEnumerator Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D3 token=0x60067D3 RVA=0x20DDB20");
    }

    [Token(Token = "0x60067D4")]
    [Address(RVA = "0x20DDBC0", Offset = "0x20DC5C0", VA = "0x1820DDBC0")]
    public void Reregister()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D4 token=0x60067D4 RVA=0x20DDBC0");
    }

    [Token(Token = "0x60067D5")]
    [Address(RVA = "0x20DDF20", Offset = "0x20DC920", VA = "0x1820DDF20")]
    private void SubscribeToReconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D5 token=0x60067D5 RVA=0x20DDF20");
    }

    [Token(Token = "0x60067D6")]
    [Address(RVA = "0x20DE020", Offset = "0x20DCA20", VA = "0x1820DE020")]
    private void SubscribeToCameraChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D6 token=0x60067D6 RVA=0x20DE020");
    }

    [Token(Token = "0x60067D7")]
    [Address(RVA = "0x20DE160", Offset = "0x20DCB60", VA = "0x1820DE160")]
    private void UnsubscribeFromCameraChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D7 token=0x60067D7 RVA=0x20DE160");
    }

    [Token(Token = "0x60067D8")]
    [Address(RVA = "0x20DE250", Offset = "0x20DCC50", VA = "0x1820DE250")]
    private void OnPlayerCameraControllerCreated(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D8 token=0x60067D8 RVA=0x20DE250");
    }

    [Token(Token = "0x60067D9")]
    [Address(RVA = "0x20DE250", Offset = "0x20DCC50", VA = "0x1820DE250")]
    private void OnMainCameraChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067D9 token=0x60067D9 RVA=0x20DE250");
    }

    [Token(Token = "0x60067DA")]
    [Address(RVA = "0x20DE250", Offset = "0x20DCC50", VA = "0x1820DE250")]
    private void RegisterMainCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DA token=0x60067DA RVA=0x20DE250");
    }

    [Token(Token = "0x60067DB")]
    [Address(RVA = "0x20DE260", Offset = "0x20DCC60", VA = "0x1820DE260")]
    private static Camera GetActiveOpticCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DB token=0x60067DB RVA=0x20DE260");
    }

    [Token(Token = "0x60067DC")]
    [Address(RVA = "0x20DE3F0", Offset = "0x20DCDF0", VA = "0x1820DE3F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DC token=0x60067DC RVA=0x20DE3F0");
    }

    [Token(Token = "0x60067DD")]
    [Address(RVA = "0x20DE9B0", Offset = "0x20DD3B0", VA = "0x1820DE9B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DD token=0x60067DD RVA=0x20DE9B0");
    }

    [Token(Token = "0x60067DE")]
    [Address(RVA = "0x20DEB40", Offset = "0x20DD540", VA = "0x1820DEB40")]
    private void OnBlindnessProtectionChanged(float blindnessProtection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DE token=0x60067DE RVA=0x20DEB40");
    }

    [Token(Token = "0x60067DF")]
    [Address(RVA = "0x20DED30", Offset = "0x20DD730", VA = "0x1820DED30")]
    private static void OnOpticEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067DF token=0x60067DF RVA=0x20DED30");
    }

    [Token(Token = "0x60067E0")]
    [Address(RVA = "0x20DEF00", Offset = "0x20DD900", VA = "0x1820DEF00")]
    private static void OnOpticDisabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E0 token=0x60067E0 RVA=0x20DEF00");
    }

    [Token(Token = "0x60067E1")]
    [Address(RVA = "0x7118F0", Offset = "0x7102F0", VA = "0x1807118F0")]
    public FlareSceneSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E1 token=0x60067E1 RVA=0x7118F0");
    }

    [Token(Token = "0x60067E2")]
    [Address(RVA = "0x20DE250", Offset = "0x20DCC50", VA = "0x1820DE250")]
    [CompilerGenerated]
    private void _003CSubscribeToReconnect_003Eb__11_0(BaseReconnectEvent _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067E2 token=0x60067E2 RVA=0x20DE250");
    }
}
