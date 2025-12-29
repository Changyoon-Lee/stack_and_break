using UnityEngine;

namespace StackAndBreak.ScriptableObjects
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "StackAndBreak/Weapons/WeaponData")]
    public class WeaponData : ScriptableObject
    {
        [Header("Weapon Info")]
        public string weaponName;
        public string description;
        public Sprite weaponIcon;

        [Header("Weapon Stats")]
        public float baseDamage = 10f;
        public float attackSpeed = 1f;
        public float attackRange = 5f;
        public float criticalChance = 0.1f;
        public float criticalDamage = 1.5f;

        [Header("Weapon Type")]
        public WeaponType weaponType;
    }

    public enum WeaponType
    {
        Melee,
        Ranged,
        Magic
    }
}

