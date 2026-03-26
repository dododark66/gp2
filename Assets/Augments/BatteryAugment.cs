using Tooling.Conductors;
using UnityEngine;

public class BatteryAugment : AugmentBase
{
    private PowerSource powerSource;

    private Conductor conductor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void onAwake()
    {
        powerSource = GetComponent<PowerSource>();
        conductor = GetComponent<Conductor>();
        powerSource.enabled = false;
        conductor.useInfluence = false;
    }

    // Update is called once per frame
    void Update()
    {
        powerSource.enabled = isActive;
        conductor.useInfluence = isActive;
    }

    public override void UnEquip()
    {
        base.UnEquip();
        conductor.useInfluence = false;
        powerSource.enabled = false;
    }
}
