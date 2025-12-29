using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Data
{
    [Serializable]
    public class CardDataRoot
    {
        public CardMeta meta;
        public List<CardData> cards;
    }

    [Serializable]
    public class CardMeta
    {
        public float store_efficiency_default;
        public int max_store_slots_default;
    }

    [Serializable]
    public class CardData
    {
        public string card_id;
        public string name;
        public string category;
        public List<string> tags;
        public CardEffects effects;
        public List<string> apply_mode;
        public float store_efficiency;
        public CardSpawnCondition spawn_condition;
        public CardSpawnWeight spawn_weight;
        public string tier;
        public bool stackable;
        public int max_stack;
    }

    [Serializable]
    public class CardEffects
    {
        // Generic effects
        public float attack_multiplier;
        public float attack_speed_multiplier;
        public float crit_chance;
        public float boss_damage_multiplier;
        public float shield_damage_multiplier;
        public float final_damage_multiplier;
        public float max_hp_multiplier;
        public float store_efficiency_bonus;
        public float damage_taken_multiplier;
        public float hp_drain_per_second;
        public float immediate_effect_bonus;
        public bool store_disabled;
        public float store_efficiency_override;
        public bool immediate_disabled;

        // Poison effects
        public float poison_dot_add;
        public float poison_damage_multiplier;
        public bool poison_explode_on_max;

        // Fire effects
        public float fire_dot_add;
        public float fire_damage_multiplier;
        public float fire_shield_damage_multiplier;
        public float fire_ignore_shield_percent;

        // Crit effects
        public float crit_damage_multiplier;

        // Charge effects
        public float charge_damage_multiplier;

        // Vulnerability effects
        public float enemy_vulnerability_add;

        // Buff effects
        public float ally_attack_speed_buff_multiplier;
        public float ally_buff_duration_multiplier;

        // Burst effects
        public float burst_damage_multiplier;

        // Team effects
        public float on_hit_team_attack_buff;
        public float boss_start_team_attack_speed;
    }

    [Serializable]
    public class CardSpawnCondition
    {
        public List<string> weapon_option_required;
        public List<string> weapon_type_required;
    }

    [Serializable]
    public class CardSpawnWeight
    {
        [field: SerializeField]
        public float baseWeight { get; set; }
    }
}

