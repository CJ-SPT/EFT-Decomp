// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.RocketLauncher.Explosion;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher;

[Token(Token = "0x2004143")]
public class RocketProjectile : MonoBehaviour
{
    [Token(Token = "0x40153C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private IPlayer _owner;

    [Token(Token = "0x40153C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Rocket _ammo;

    [Token(Token = "0x40153C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Weapon _weapon;

    [Token(Token = "0x40153C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private RocketSettings _settings;

    [Token(Token = "0x40153C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private ExplosionModel _explosionModel;

    [Token(Token = "0x40153C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private BackblastModel _backBlastModel;

    [Token(Token = "0x40153C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private ArmingModel _armingModel;

    [Token(Token = "0x40153C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Shot _rocketShot;

    [Token(Token = "0x40153C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private RocketSoundPlayer _soundPlayer;

    [Token(Token = "0x40153CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private bool _isLaunched;

    [Token(Token = "0x40153CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private IEnumerator _explosionCoroutine;

    [Token(Token = "0x40153CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Coroutine _coneBlastCoroutine;

    [Token(Token = "0x40153CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x40153CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private EFT.InventoryLogic.RocketLauncher SourceWeapon__BackingField;

    [Token(Token = "0x40153CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action m_OnExplosionStartEvent;

    [Token(Token = "0x40153D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private IBallisticsCalculator _ballisticCalculator;

    [Token(Token = "0x17003DF3")]
    public string ProfileId
    {
        [Token(Token = "0x6018DE5")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018DE5 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x6018DE6")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE6 token=0x6018DE6 RVA=0x722970"); }
    }

    [Token(Token = "0x17003DF4")]
    public EFT.InventoryLogic.RocketLauncher SourceWeapon
    {
        [Token(Token = "0x6018DE7")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018DE7 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceWeapon__BackingField;
        }
        [Token(Token = "0x6018DE8")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE8 token=0x6018DE8 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17003DF5")]
    public RocketSettings RocketSettings
    {
        [Token(Token = "0x6018DEB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06018DEB nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x14000505")]
    public event Action OnExplosionStartEvent
    {
        [Token(Token = "0x6018DE9")]
        [Address(RVA = "0x19C15E0", Offset = "0x19BFFE0", VA = "0x1819C15E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DE9 token=0x6018DE9 RVA=0x19C15E0"); }
        [Token(Token = "0x6018DEA")]
        [Address(RVA = "0x19C16E0", Offset = "0x19C00E0", VA = "0x1819C16E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DEA token=0x6018DEA RVA=0x19C16E0"); }
    }

    [Token(Token = "0x6018DEC")]
    [Address(RVA = "0x19C17E0", Offset = "0x19C01E0", VA = "0x1819C17E0")]
    public RocketProjectile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DEC token=0x6018DEC RVA=0x19C17E0");
    }

    [Token(Token = "0x6018DED")]
    [Address(RVA = "0x19C1BE0", Offset = "0x19C05E0", VA = "0x1819C1BE0")]
    public void Initialize(RocketSettings settings, IPlayer owner, Ammo ammo, Weapon weapon, [Optional] Transform smokeport)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DED token=0x6018DED RVA=0x19C1BE0");
    }

    [Token(Token = "0x6018DEE")]
    [Address(RVA = "0x19C2620", Offset = "0x19C1020", VA = "0x1819C2620")]
    public void Launch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DEE token=0x6018DEE RVA=0x19C2620");
    }

    [Token(Token = "0x6018DEF")]
    [Address(RVA = "0x19C2860", Offset = "0x19C1260", VA = "0x1819C2860")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DEF token=0x6018DEF RVA=0x19C2860");
    }

    [Token(Token = "0x6018DF0")]
    [Address(RVA = "0x19C2870", Offset = "0x19C1270", VA = "0x1819C2870")]
    private void RocketTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF0 token=0x6018DF0 RVA=0x19C2870");
    }

    [Token(Token = "0x6018DF1")]
    [Address(RVA = "0x19C2C40", Offset = "0x19C1640", VA = "0x1819C2C40")]
    private void CreateShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF1 token=0x6018DF1 RVA=0x19C2C40");
    }

    [Token(Token = "0x6018DF2")]
    [Address(RVA = "0x19C2F30", Offset = "0x19C1930", VA = "0x1819C2F30")]
    private bool CheckPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF2 token=0x6018DF2 RVA=0x19C2F30");
    }

    [Token(Token = "0x6018DF3")]
    [Address(RVA = "0x19C3120", Offset = "0x19C1B20", VA = "0x1819C3120")]
    private void Explosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF3 token=0x6018DF3 RVA=0x19C3120");
    }

    [Token(Token = "0x6018DF4")]
    [Address(RVA = "0x19C32B0", Offset = "0x19C1CB0", VA = "0x1819C32B0")]
    private Vector3 CalculatePositionForEpicenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF4 token=0x6018DF4 RVA=0x19C32B0");
    }

    [Token(Token = "0x6018DF5")]
    [Address(RVA = "0x19C36D0", Offset = "0x19C20D0", VA = "0x1819C36D0")]
    private bool TryGlassCollision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF5 token=0x6018DF5 RVA=0x19C36D0");
    }

    [Token(Token = "0x6018DF6")]
    [Address(RVA = "0x19C3A00", Offset = "0x19C2400", VA = "0x1819C3A00")]
    private void TryVehicleCollision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF6 token=0x6018DF6 RVA=0x19C3A00");
    }

    [Token(Token = "0x6018DF7")]
    [Address(RVA = "0x19C3B80", Offset = "0x19C2580", VA = "0x1819C3B80")]
    private void ProceedDamage(BodyPartCollider bodyPart, IPlayer player, Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF7 token=0x6018DF7 RVA=0x19C3B80");
    }

    [Token(Token = "0x6018DF8")]
    [Address(RVA = "0x19C4380", Offset = "0x19C2D80", VA = "0x1819C4380")]
    private float CalculateDmgByVelocityAndBodyPart(BodyPartCollider bodyPart, Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF8 token=0x6018DF8 RVA=0x19C4380");
    }

    [Token(Token = "0x6018DF9")]
    [Address(RVA = "0x19C44A0", Offset = "0x19C2EA0", VA = "0x1819C44A0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DF9 token=0x6018DF9 RVA=0x19C44A0");
    }

    [Token(Token = "0x6018DFA")]
    [Address(RVA = "0x19C4600", Offset = "0x19C3000", VA = "0x1819C4600")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DFA token=0x6018DFA RVA=0x19C4600");
    }

    [Token(Token = "0x6018DFB")]
    [Address(RVA = "0x19C4750", Offset = "0x19C3150", VA = "0x1819C4750")]
    private void SetVisibleModel(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DFB token=0x6018DFB RVA=0x19C4750");
    }

    [Token(Token = "0x6018DFC")]
    [Address(RVA = "0x19C49D0", Offset = "0x19C33D0", VA = "0x1819C49D0")]
    private void OnExplosionCompleated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DFC token=0x6018DFC RVA=0x19C49D0");
    }

    [Token(Token = "0x6018DFD")]
    [Address(RVA = "0x19C4A70", Offset = "0x19C3470", VA = "0x1819C4A70")]
    protected void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DFD token=0x6018DFD RVA=0x19C4A70");
    }
}
