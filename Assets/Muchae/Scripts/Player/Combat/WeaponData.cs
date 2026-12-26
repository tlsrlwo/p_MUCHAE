using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Muchae/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public int weaponId;
    public float damage;
    public float attackDuration;
}