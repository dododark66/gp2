using Tooling.Conductors;
using UnityEngine;

public class BatteryAugment : AugmentBase
{
    private PowerSource powerSource;

    private Conductor conductor;

    protected override void Awake()
    {
        base.Awake();
        powerSource = GetComponent<PowerSource>();
        conductor = GetComponent<Conductor>();
        powerSource.enabled = false;
        conductor.SetPowerSuppressed( true );
    }

    protected override void Start()
    {
        SetAudio( FMODEvents.Instance.m_batteryActive, FMODEvents.Instance.m_batteryEnabled, FMODEvents.Instance.m_batteryDisabled );
        base.Start();
    }

    public override void Update()
    {
        base.Update();
        powerSource.enabled = isActive;
        conductor.SetPowerSuppressed( !isActive );
    }

    public override void UnEquip()
    {
        base.UnEquip();
        conductor.SetPowerSuppressed( true );
        powerSource.enabled = false;
    }

    public override void Equip( PlayerMovement newOwner )
    {
        base.Equip(newOwner);
        conductor.SetPowerSuppressed( false );
    }
}
