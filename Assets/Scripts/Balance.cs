using System;
using UnityEngine;

namespace Corehold
{
    // Every tuning number and every level layout lives in Assets/Resources/balance.json.
    // This file only describes the shape of that data and the formulas that use it.

    [Serializable]
    public class BalanceData
    {
        public EconomyConfig economy;
        public WaveScaling waves;
        public EnemyConfig[] enemies;
        public TowerConfig[] towers;
        public LevelConfig[] levels;            // generated from campaign at load time
        public EndlessConfig endless;
        public CampaignConfig campaign;
        public AdsConfig ads;
        public LinksConfig links;

        public EnemyConfig Enemy(string id) =>
            Array.Find(enemies, e => e.id == id) ?? throw new InvalidOperationException($"balance.json: unknown enemy '{id}'");

        public TowerConfig Tower(string id) =>
            Array.Find(towers, t => t.id == id) ?? throw new InvalidOperationException($"balance.json: unknown tower '{id}'");
    }

    [Serializable]
    public class EconomyConfig
    {
        public float sellRefund;        // share of everything spent on a tower that selling returns
        public float timeBetweenWaves;  // seconds after a wave finishes spawning before the next starts on its own
        public float firstWaveDelay;    // seconds after the level starts before the first wave starts on its own
        public float roadWidth;
    }

    // AdMob ad units (empty = Google test unit) and how often ads appear. Development builds always use test units.
    [Serializable]
    public class AdsConfig
    {
        public string androidInterstitial, androidRewarded, iosInterstitial, iosRewarded;
        public int interstitialFromMission;     // no interstitials before this mission number (1-based)
        public int interstitialEveryResults;    // at most one interstitial per this many finished missions
        public float interstitialCooldown;      // and at least this many seconds apart
        public int reviveLives;                 // lives restored by the rewarded "continue" on the defeat screen
    }

    [Serializable]
    public class WaveScaling
    {
        public float healthGrowth;      // enemy health multiplier per wave inside a level
    }

    [Serializable]
    public class EnemyConfig
    {
        public string id;               // see balance.json; bosses have boss = true
        public string label;
        public string info;             // one line shown when the enemy first appears
        public float health;
        public float speed;             // world units per second
        public int reward;              // coins per kill
        public int leakDamage;          // lives lost when it reaches the base
        public bool air;                // only towers with hitsAir can shoot it
        public float size;              // model size in world units
        public int threat;              // cost in an endless-mode wave budget
        public string spawnOnDeath;     // e.g. an APC drops soldiers when destroyed
        public int spawnCount;
        public bool boss;               // big health bar, camera shake, own model
        public float armor;             // flat damage reduction per hit (at least a quarter always gets through)
        public float healRadius, healRate;      // heals others in reach by healRate * their max health per second
        public string launch;           // keeps launching these while alive
        public float launchEvery;
    }

    [Serializable]
    public class TowerConfig
    {
        public string id;               // mg | cannon | aa | flame | tesla | mortar | sniper | cryo
        public string label;
        public string role;             // one-line description for the build panel
        public int cost;
        public float damage, damagePerLevel;
        public float fireRate, fireRatePerLevel;    // shots per second
        public float range, rangePerLevel;
        public string attack;           // projectile | chain (instant, jumps) | instant (hitscan) | pulse (area around the tower)
        public float splash;            // 0 = single target
        public bool hitsGround, hitsAir;
        public string projectile;       // bullet | shell | missile | flame | mortar
        public float projectileSpeed;
        public string target;           // "" = furthest along the road, "strongest" = most health
        public float minRange;          // cannot hit closer than this (mortar)
        public float burn, burnPerLevel, burnTime;      // damage per second after a hit, for burnTime seconds
        public int chain;               // extra targets a chain attack jumps to (plus one per level)
        public float chainRange;
        public float slow, slowPerLevel, slowTime;      // speed reduction share, for slowTime seconds
        public int upgradeCost;
        public float upgradeCostGrowth;
        public int maxLevel;            // number of upgrades available
    }

    // Links: two different towers on nearby pads form a named combo (see "links" in balance.json).
    // Every effect applies to both towers of the pair; a tower takes part in at most maxPerTower links.
    [Serializable]
    public class LinksConfig
    {
        public float range;             // max distance between the two pads
        public int maxPerTower;
        public float igniteTime;        // how long "ignite" burns last
        public float chillTime;         // how long "chill" slows last
        public LinkConfig[] combos;

        public LinkConfig Find(string x, string y)
        {
            if (combos == null || x == y) return null;
            foreach (var c in combos)
                if ((c.a == x && c.b == y) || (c.a == y && c.b == x)) return c;
            return null;
        }
    }

    [Serializable]
    public class LinkConfig
    {
        public string id;               // localization key link.<id>
        public string a, b;             // tower ids
        public string color;            // hex colour of the cable and the banner
        public float damage, rate, range;       // bonus shares (0.25 = +25%)
        public float ignite;            // hits set enemies on fire with this many damage per second
        public float shatter;           // bonus damage share against slowed enemies
        public float chill;             // hits slow enemies by this share
        public int chain;               // extra chain-lightning jumps
        public bool hitsAir;            // ground-only towers can also hit aircraft

        // First campaign mission where both towers are available.
        public int Unlock(CampaignConfig c) => Mathf.Max(c.TowerLevel(a), c.TowerLevel(b));
        public bool Has(string tower) => a == tower || b == tower;
        public string Partner(string tower) => a == tower ? b : a;
    }

    [Serializable]
    public class LevelConfig
    {
        public string name;
        public int number;              // 1-based mission number
        public Biome biome;
        public string newEnemy;         // enemy introduced by this mission, if any
        public string boss;             // boss of this mission, if any
        public int lives;
        public int startCoins;
        public float healthMultiplier;  // enemy health multiplier for the whole level
        public Vector2[] path;          // waypoints; the first is extended to the screen edge, the last is the base
        public Vector2[] spots;         // where towers can be built
        public WaveConfig[] waves;
    }

    [Serializable]
    public class CampaignConfig
    {
        public int levels;
        public BiomeStart[] biomes;
        public string[] startEnemies;
        public EnemyUnlock[] enemyIntro, bossIntro;
        public TowerUnlock[] towerUnlock;
        public int lives, bossLives;
        public int startCoins, startCoinsPerLevel;
        public float healthPerLevel;
        public int waves, levelsPerExtraWave, maxWaves;
        public float budget, budgetPerLevel, budgetGrowthPerWave, spawnInterval;
        public int pads;

        public int TowerLevel(string tower)
        {
            foreach (var u in towerUnlock) if (u.tower == tower) return u.level;
            return 1;
        }
    }

    public enum Biome { Grass, Desert, Snow, Autumn }

    [Serializable]
    public class BiomeStart
    {
        public string name;
        public int from;
    }

    [Serializable]
    public class TowerUnlock
    {
        public string tower;
        public int level;
    }

    // Endless mode: one map, waves generated from a growing threat budget.
    [Serializable]
    public class EndlessConfig
    {
        public string name;
        public int lives, startCoins;
        public float budget, budgetGrowth, healthGrowth;
        public int bossEvery;
        public float spawnInterval;
        public EnemyUnlock[] unlocks;
        public Vector2[] path;
        public Vector2[] spots;

        public LevelConfig ToLevel() => new LevelConfig
        {
            name = name, lives = lives, startCoins = startCoins, healthMultiplier = 1f,
            path = path, spots = spots, waves = new WaveConfig[0],
        };
    }

    [Serializable]
    public class EnemyUnlock
    {
        public string enemy;
        public int wave;                // first endless wave (0-based) that may contain it
        public int level;               // campaign: first mission (1-based) that has it
    }

    [Serializable]
    public class WaveConfig
    {
        public SpawnGroup[] groups;
    }

    [Serializable]
    public class SpawnGroup
    {
        public string enemy;
        public int count;
        public float interval;          // seconds between spawns in this group
        public float delay;             // seconds after the wave starts before the first spawn
    }

    // The growth formulas. waveIndex starts at 0, level (tower upgrade level) starts at 0.
    public static class Formulas
    {
        public static float EnemyHealth(EnemyConfig e, LevelConfig level, WaveScaling w, int waveIndex) =>
            e.health * level.healthMultiplier * Mathf.Pow(w.healthGrowth, waveIndex);

        public static float TowerDamage(TowerConfig t, int level) => t.damage + t.damagePerLevel * level;
        public static float TowerFireRate(TowerConfig t, int level) => t.fireRate + t.fireRatePerLevel * level;
        public static float TowerRange(TowerConfig t, int level) => t.range + t.rangePerLevel * level;

        public static int UpgradeCost(TowerConfig t, int level) =>
            Mathf.RoundToInt(t.upgradeCost * Mathf.Pow(t.upgradeCostGrowth, level));

        public static int SellValue(int totalSpent, EconomyConfig e) =>
            Mathf.FloorToInt(totalSpent * e.sellRefund);

        // A built tower's stats including the bonuses of its links.
        public static float TowerDamage(Tower t, int level) => TowerDamage(t.type, level) * (1f + t.linkDamage);
        public static float TowerFireRate(Tower t, int level) => TowerFireRate(t.type, level) * (1f + t.linkRate);
        public static float TowerRange(Tower t, int level) => TowerRange(t.type, level) * (1f + t.linkRange);
        public static int ChainTargets(Tower t) => ChainTargets(t.type, t.level) + t.linkChain;
        public static float Shatter(float damage, float shatter, bool slowed) => slowed ? damage * (1f + shatter) : damage;

        public static float Burn(TowerConfig t, int level) => t.burn + t.burnPerLevel * level;
        public static int ChainTargets(TowerConfig t, int level) => t.chain + level;
        public static float Slow(TowerConfig t, int level) => Mathf.Clamp(t.slow + t.slowPerLevel * level, 0f, 0.9f);

        // Armour soaks a flat amount per hit; at least a quarter of every hit gets through.
        public static float AfterArmor(float damage, float armor) => Mathf.Max(damage * 0.25f, damage - armor);

        public static float EndlessBudget(EndlessConfig e, int waveIndex) => e.budget * Mathf.Pow(e.budgetGrowth, waveIndex);
        public static float EndlessHealth(EnemyConfig enemy, EndlessConfig e, int waveIndex) =>
            enemy.health * Mathf.Pow(e.healthGrowth, waveIndex);
    }

    public static class Balance
    {
        public static BalanceData Load()
        {
            var asset = Resources.Load<TextAsset>("balance");
            if (asset == null)
                throw new InvalidOperationException("Assets/Resources/balance.json is missing");
            var data = JsonUtility.FromJson<BalanceData>(asset.text);
            data.levels = Campaign.Generate(data);
            return data;
        }
    }
}
