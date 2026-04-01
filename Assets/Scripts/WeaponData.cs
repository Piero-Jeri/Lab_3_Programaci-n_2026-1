using UnityEngine;

public class WeaponData
{
    private int damage;
    private float range;

    public WeaponData (int damage, float range)
    {
        this.damage = damage;
        this.range = range;
    }


    public void SetDamage(int damage)
    {
        this.damage = damage;
    }
    public void SetRange(float range)
    {
        this.range = range;
    }

    public int Damage => damage;
    public float Range => range;


}
