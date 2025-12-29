using UnityEngine;

namespace StackAndBreak.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PetData", menuName = "StackAndBreak/Pets/PetData")]
    public class PetData : ScriptableObject
    {
        [Header("Pet Info")]
        public string petName;
        public string description;
        public Sprite petIcon;
        public GameObject petPrefab;

        [Header("Pet Stats")]
        public float maxHP = 100f;
        public float baseDamage = 10f;
        public float attackSpeed = 1f;
        public float moveSpeed = 3f;
        public float attackRange = 2f;
        public float followDistance = 5f;

        [Header("Pet Abilities")]
        public PetAbility[] abilities;
    }

    [System.Serializable]
    public class PetAbility
    {
        public string abilityName;
        public float cooldown;
        public float damage;
        public float duration;
    }
}

