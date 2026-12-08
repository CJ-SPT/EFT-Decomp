// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.PrefabSettings;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20021AF")]
public sealed class TripwireVisualPlacer : MonoBehaviour
{
    [Token(Token = "0x400C1FA")]
    private const float SPHERE_RADIUS = 0.05f;

    [Token(Token = "0x400C1FB")]
    private const float MAX_RAY_DISTANCE = 3f;

    [Token(Token = "0x400C1FC")]
    private const int FRAME_VALID_TIMES = 5;

    [Token(Token = "0x400C1FD")]
    private const float MIN_SIZE_VALUE = 0.07f;

    [Token(Token = "0x400C1FE")]
    private const float MIN_PREVIEW_LENGTH = 0.3f;

    [Token(Token = "0x400C1FF")]
    private const float MIN_MAGNITUDE = 0.001f;

    [Token(Token = "0x400C200")]
    public const string PLANT_UNAVAILABLE_MESSAGE = "Tripwire/PlantUnavailable";

    [Token(Token = "0x400C201")]
    private const string PLANT_UNAVAILABLE_BAD_HEIGHT_MESSAGE = "Tripwire/PlantUnavailable/Height";

    [Token(Token = "0x400C202")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _firstTripwire;

    [Token(Token = "0x400C203")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _secondTripwire;

    [Token(Token = "0x400C204")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _firstTripwirePivot;

    [Token(Token = "0x400C205")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private PreviewMaterialSetter _firstMaterialSetter;

    [Token(Token = "0x400C206")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TripwireProceduralMesh _line;

    [Token(Token = "0x400C207")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _validPlaceColor;

    [Token(Token = "0x400C208")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Color _invalidPlaceColor;

    [Token(Token = "0x400C209")]
    [FieldOffset(Offset = "0x68")]
    private GameObject _currentPoint;

    [Token(Token = "0x400C20A")]
    [FieldOffset(Offset = "0x70")]
    private DateTime _lastUpdate;

    [Token(Token = "0x400C20B")]
    [FieldOffset(Offset = "0x78")]
    private bool _hitValid;

    [Token(Token = "0x400C20C")]
    [FieldOffset(Offset = "0x79")]
    private bool _distanceValid;

    [Token(Token = "0x400C20D")]
    [FieldOffset(Offset = "0x7A")]
    private bool _heightValid;

    [Token(Token = "0x400C20E")]
    [FieldOffset(Offset = "0x80")]
    private RaycastHit _lastHit;

    [Token(Token = "0x400C20F")]
    [FieldOffset(Offset = "0xB0")]
    private bool _linecastValid;

    [Token(Token = "0x400C210")]
    [FieldOffset(Offset = "0xB8")]
    private TripwireVisual _grenadeVisual;

    [Token(Token = "0x400C211")]
    [FieldOffset(Offset = "0xC0")]
    private Transform _secondTripwirePivot;

    [Token(Token = "0x400C212")]
    [FieldOffset(Offset = "0xC8")]
    private PreviewMaterialSetter _secondMaterialSetter;

    [Token(Token = "0x400C213")]
    [FieldOffset(Offset = "0xD0")]
    private bool _sizeValid;

    [Token(Token = "0x400C214")]
    [FieldOffset(Offset = "0xD4")]
    private int _minValidFrames;

    [Token(Token = "0x400C215")]
    [FieldOffset(Offset = "0xD8")]
    private Vector3 _rootPosition;

    [Token(Token = "0x400C216")]
    [FieldOffset(Offset = "0xE8")]
    private RaycastHit _lastFirstValidationHit;

    [Token(Token = "0x400C217")]
    [FieldOffset(Offset = "0x118")]
    private RaycastHit _lastSecondValidationHit;

    [Token(Token = "0x400C218")]
    [FieldOffset(Offset = "0x148")]
    private float _maxPreviewLengthSqr;

    [Token(Token = "0x400C219")]
    [FieldOffset(Offset = "0x14C")]
    private float _minPreviewLengthSqr;

    [Token(Token = "0x400C21A")]
    [FieldOffset(Offset = "0x150")]
    private float _maxLengthSqr;

    [Token(Token = "0x400C21B")]
    [FieldOffset(Offset = "0x154")]
    private float _minLengthSqr;

    [Token(Token = "0x400C21C")]
    [FieldOffset(Offset = "0x158")]
    private double _maxTripwireToPlayerDistanceSqr;

    [Token(Token = "0x400C21D")]
    [FieldOffset(Offset = "0x160")]
    private float _minMagnitudeSqr;

    [Token(Token = "0x400C21E")]
    [FieldOffset(Offset = "0x164")]
    [CompilerGenerated]
    private bool AllowToPlantTripwire__BackingField;

    [Token(Token = "0x400C21F")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private ETripwirePlanState TripwirePlanState__BackingField;

    [Token(Token = "0x400C220")]
    [FieldOffset(Offset = "0x16C")]
    [CompilerGenerated]
    private bool PlantEnabled__BackingField;

    [Token(Token = "0x400C221")]
    [FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Vector3 FirstPlantPosition__BackingField;

    [Token(Token = "0x400C222")]
    [FieldOffset(Offset = "0x17C")]
    [CompilerGenerated]
    private Vector3 SecondPlantPosition__BackingField;

    [Token(Token = "0x17001EF2")]
    private static LayerMask PlantTripwireLayerMask
    {
        [Token(Token = "0x600D9B4")]
        [Address(RVA = "0xBC31F0", Offset = "0xBC1BF0", VA = "0x180BC31F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9B4 token=0x600D9B4 RVA=0xBC31F0"); }
    }

    [Token(Token = "0x17001EF3")]
    private bool AllowToPlantTripwire
    {
        [Token(Token = "0x600D9B5")]
        [Address(RVA = "0xBC3250", Offset = "0xBC1C50", VA = "0x180BC3250")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D9B5 nativeRVA=0xBC3250.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowToPlantTripwire__BackingField;
        }
        [Token(Token = "0x600D9B6")]
        [Address(RVA = "0xBC3260", Offset = "0xBC1C60", VA = "0x180BC3260")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600D9B6 nativeRVA=0xBC3260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AllowToPlantTripwire__BackingField = value;
        }
    }

    [Token(Token = "0x17001EF4")]
    public ETripwirePlanState TripwirePlanState
    {
        [Token(Token = "0x600D9B7")]
        [Address(RVA = "0xBC3270", Offset = "0xBC1C70", VA = "0x180BC3270")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D9B7 nativeRVA=0xBC3270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TripwirePlanState__BackingField;
        }
        [Token(Token = "0x600D9B8")]
        [Address(RVA = "0xBC3280", Offset = "0xBC1C80", VA = "0x180BC3280")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D9B8 nativeRVA=0xBC3280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TripwirePlanState__BackingField = value;
        }
    }

    [Token(Token = "0x17001EF5")]
    public bool PlantEnabled
    {
        [Token(Token = "0x600D9B9")]
        [Address(RVA = "0xBC3290", Offset = "0xBC1C90", VA = "0x180BC3290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D9B9 nativeRVA=0xBC3290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlantEnabled__BackingField;
        }
        [Token(Token = "0x600D9BA")]
        [Address(RVA = "0xBC32A0", Offset = "0xBC1CA0", VA = "0x180BC32A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D9BA nativeRVA=0xBC32A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlantEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17001EF6")]
    public Vector3 FirstPlantPosition
    {
        [Token(Token = "0x600D9BB")]
        [Address(RVA = "0xBC32B0", Offset = "0xBC1CB0", VA = "0x180BC32B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9BB token=0x600D9BB RVA=0xBC32B0"); }
        [Token(Token = "0x600D9BC")]
        [Address(RVA = "0xBC32D0", Offset = "0xBC1CD0", VA = "0x180BC32D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9BC token=0x600D9BC RVA=0xBC32D0"); }
    }

    [Token(Token = "0x17001EF7")]
    public Vector3 SecondPlantPosition
    {
        [Token(Token = "0x600D9BD")]
        [Address(RVA = "0xBC32F0", Offset = "0xBC1CF0", VA = "0x180BC32F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9BD token=0x600D9BD RVA=0xBC32F0"); }
        [Token(Token = "0x600D9BE")]
        [Address(RVA = "0xBC3310", Offset = "0xBC1D10", VA = "0x180BC3310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9BE token=0x600D9BE RVA=0xBC3310"); }
    }

    [Token(Token = "0x17001EF8")]
    private TripwiresGlobalSettings TripwiresSettings
    {
        [Token(Token = "0x600D9BF")]
        [Address(RVA = "0xBC3330", Offset = "0xBC1D30", VA = "0x180BC3330")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9BF token=0x600D9BF RVA=0xBC3330"); }
    }

    [Token(Token = "0x600D9C0")]
    [Address(RVA = "0xBC3430", Offset = "0xBC1E30", VA = "0x180BC3430")]
    public void Init(ThrowWeap grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C0 token=0x600D9C0 RVA=0xBC3430");
    }

    [Token(Token = "0x600D9C1")]
    [Address(RVA = "0xBC37D0", Offset = "0xBC21D0", VA = "0x180BC37D0")]
    public void InitFirstPoint(Ray interactionOrigin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C1 token=0x600D9C1 RVA=0xBC37D0");
    }

    [Token(Token = "0x600D9C2")]
    [Address(RVA = "0xBC3990", Offset = "0xBC2390", VA = "0x180BC3990")]
    public void InitSecondPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C2 token=0x600D9C2 RVA=0xBC3990");
    }

    [Token(Token = "0x600D9C3")]
    [Address(RVA = "0xBC3BE0", Offset = "0xBC25E0", VA = "0x180BC3BE0")]
    public void ClearPlanting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C3 token=0x600D9C3 RVA=0xBC3BE0");
    }

    [Token(Token = "0x600D9C4")]
    [Address(RVA = "0xBC3FA0", Offset = "0xBC29A0", VA = "0x180BC3FA0")]
    public bool CanStartPlanting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C4 token=0x600D9C4 RVA=0xBC3FA0");
    }

    [Token(Token = "0x600D9C5")]
    [Address(RVA = "0xBC41F0", Offset = "0xBC2BF0", VA = "0x180BC41F0")]
    private void SetAvailableMaterial(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C5 token=0x600D9C5 RVA=0xBC41F0");
    }

    [Token(Token = "0x600D9C6")]
    [Address(RVA = "0xBC4310", Offset = "0xBC2D10", VA = "0x180BC4310")]
    public void ProcessPlacement(Ray interactionOrigin, Vector3 rootPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C6 token=0x600D9C6 RVA=0xBC4310");
    }

    [Token(Token = "0x600D9C7")]
    [Address(RVA = "0xBC4800", Offset = "0xBC3200", VA = "0x180BC4800")]
    private Vector3 SphereCastPosition(Ray interactionOrigin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C7 token=0x600D9C7 RVA=0xBC4800");
    }

    [Token(Token = "0x600D9C8")]
    [Address(RVA = "0xBC4C20", Offset = "0xBC3620", VA = "0x180BC4C20")]
    private bool ValidateSecondState(Vector3 rootPosition, ref Vector3 targetPosition, Ray interactionRay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C8 token=0x600D9C8 RVA=0xBC4C20");
    }

    [Token(Token = "0x600D9C9")]
    [Address(RVA = "0xBC5D50", Offset = "0xBC4750", VA = "0x180BC5D50")]
    public TripwireVisualPlacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9C9 token=0x600D9C9 RVA=0xBC5D50");
    }
}
