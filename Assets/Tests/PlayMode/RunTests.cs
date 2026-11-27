using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Corehold.Tests
{
    // Plays real levels in the real scene, sped up, driving them through the real UI buttons.
    public class RunTests
    {
        const float TimeScale = 20f;
        const float TimeoutSeconds = 240f;

        [TearDown]
        public void TearDown() => Time.timeScale = 1f;

        IEnumerator LoadScene()
        {
            Progress.ResetAll();
            Loc.Set("en");
            SceneManager.LoadScene("Main");
            yield return null;
            yield return null;
            Assert.NotNull(Game.Instance, "Bootstrap did not create the Game");
            Assert.AreEqual(GameState.Menu, Game.Instance.State);
        }

        [UnityTest]
        public IEnumerator Undefended_LevelFails_ThenRetryResets()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            Assert.AreEqual(GameState.Playing, game.State);
            int startCoins = game.Coins;

            Click("WaveButton");
            Assert.AreEqual(1, game.WavesStarted);
            Time.timeScale = TimeScale;

            yield return WaitUntil(() => game.State == GameState.Lost, "level to be lost");
            Assert.AreEqual(0, game.Lives);
            Assert.IsTrue(GameObject.Find("ResultPanel") != null, "result screen not shown");
            Debug.Log($"[RunTests] undefended: lost on wave {game.WavesStarted}");

            Click("RetryButton");
            Assert.AreEqual(GameState.Playing, game.State);
            Assert.AreEqual(0, game.WavesStarted);
            Assert.AreEqual(startCoins, game.Coins);
            Assert.AreEqual(game.Level.lives, game.Lives);
            Assert.AreEqual(0, game.EnemyCount);
        }

        // Defeat screen offers one rewarded "continue" (granted instantly in the editor), then never again.
        [UnityTest]
        public IEnumerator Defeat_RewardedRevive_ContinuesOnce()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            Click("WaveButton");
            Time.timeScale = TimeScale;
            yield return WaitUntil(() => game.State == GameState.Lost, "level to be lost");
            yield return new WaitForSecondsRealtime(0.2f); // UI refresh shows the button
            Click("ReviveButton");
            Assert.AreEqual(GameState.Playing, game.State);
            Assert.AreEqual(game.Balance.ads.reviveLives, game.Lives);
            Assert.IsTrue(game.Revived);

            Time.timeScale = TimeScale;
            yield return WaitUntil(() => game.State == GameState.Lost, "level to be lost again");
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.IsNull(GameObject.Find("ReviveButton"), "revive must be offered only once per attempt");
            Click("RetryButton");
            Assert.IsFalse(game.Revived);
        }

        [UnityTest]
        public IEnumerator FirstWave_StartsOnItsOwn()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            Assert.AreEqual(0, game.WavesStarted);
            float delay = game.Balance.economy.firstWaveDelay;
            Assert.Greater(delay, 0f);
            Time.timeScale = TimeScale;
            float start = Time.time;
            yield return WaitUntil(() => game.WavesStarted == 1, "the first wave to start without a tap");
            Assert.AreEqual(delay, Time.time - start, 0.5f, "first wave started at the wrong time");
        }

        [UnityTest]
        public IEnumerator BuildUpgradeSell_ThroughPanels()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            game.AddCoins(1000);

            game.Select(0);
            Assert.IsTrue(GameObject.Find("BuildPanel") != null, "build panel not shown");
            int before = game.Coins;
            Click("Build_mg");
            Assert.NotNull(game.Spots[0].tower, "tower not built");
            Assert.AreEqual(before - game.Balance.Tower("mg").cost, game.Coins);
            Assert.IsTrue(GameObject.Find("TowerPanel") != null, "tower panel not shown after building");

            for (int i = 0; i < 3; i++) Click("UpgradeButton");
            Assert.AreEqual(3, game.Spots[0].tower.level);
            Assert.IsFalse(game.TryUpgrade(), "upgraded past max level");

            int spent = game.Spots[0].tower.spent;
            before = game.Coins;
            Click("SellButton");
            Assert.IsNull(game.Spots[0].tower, "tower not sold");
            Assert.AreEqual(before + Formulas.SellValue(spent, game.Balance.economy), game.Coins);
        }

        // Mission 1: a machine gun and a cannon on neighbouring pads link up (Crossfire) and both fire faster.
        [UnityTest]
        public IEnumerator Links_NeighbouringTowersLink_AndSellingBreaksTheLink()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            game.AddCoins(1000);

            var spots = game.Spots;
            float r2 = game.Balance.links.range * game.Balance.links.range;
            int a = -1, b = -1;
            for (int i = 0; i < spots.Count && a < 0; i++)
                for (int j = i + 1; j < spots.Count; j++)
                    if ((spots[i].position - spots[j].position).sqrMagnitude <= r2) { a = i; b = j; break; }
            Assert.GreaterOrEqual(a, 0, "no neighbouring pads in mission 1");

            game.Select(a);
            Click("Build_mg");
            Assert.AreEqual(0, game.Links.Count);
            var mg = spots[a].tower;
            float baseRate = Formulas.TowerFireRate(mg, mg.level);

            game.Select(b);
            yield return new WaitForSecondsRealtime(0.15f);     // build panel refresh
            Assert.IsTrue(GameObject.Find("Build_cannon/LinkBadge") != null, "build card does not show the link");
            Click("Build_cannon");
            Assert.AreEqual(1, game.Links.Count, "towers did not link");
            Assert.AreEqual("crossfire", game.Links[0].config.id);
            Assert.Greater(Formulas.TowerFireRate(mg, mg.level), baseRate * 1.2f, "link bonus not applied");
            Assert.AreEqual(1, spots[b].tower.links.Count);
            Assert.IsTrue(GameObject.Find("LinkBanner") != null, "link banner not shown");

            Click("SellButton");
            Assert.AreEqual(0, game.Links.Count, "link survived selling a tower");
            Assert.AreEqual(baseRate, Formulas.TowerFireRate(mg, mg.level), 1e-4f);
        }

        [UnityTest]
        public IEnumerator Missions_UnlockInOrder_AndAreWonWithFullDefence()
        {
            yield return LoadScene();
            var game = Game.Instance;
            Assert.IsFalse(game.IsLevelUnlocked(1), "mission 2 must start locked");
            Click("Level_2");
            Assert.IsNull(GameObject.Find("PlayButton"), "a locked mission opened its card");

            // The first missions through the real UI, one after another.
            OpenLevel(1);
            for (int level = 0; level < 3; level++)
            {
                Assert.AreEqual(level, game.LevelIndex);
                yield return WinCurrentLevel(game);
                Assert.IsTrue(game.IsLevelUnlocked(level + 1), $"mission {level + 2} did not unlock");
                Click("NextLevelButton");
                DismissIntro();
            }

            // Spot checks deeper in the campaign (one per zone and the finale).
            foreach (int number in new[] { 10, 30, 50, 75, 100 })
            {
                game.LoadLevel(number - 1);
                DismissIntro();
                yield return WinCurrentLevel(game);
            }
        }

        IEnumerator WinCurrentLevel(Game game)
        {
            FortifyAllSpots(game);
            Click("WaveButton");
            Time.timeScale = TimeScale;
            yield return WaitUntil(() => game.State != GameState.Playing, $"mission {game.Level.number} to finish");
            Assert.AreEqual(GameState.Won, game.State, $"mission {game.Level.number} lost on wave {game.WavesStarted}");
            Debug.Log($"[RunTests] mission {game.Level.number} ({game.Level.biome}) won, kills {game.Kills}, lives {game.Lives}/{game.Level.lives}");
        }

        // Unlocked tower types in turn on every pad, fully upgraded, so each attack kind gets exercised.
        static void FortifyAllSpots(Game game)
        {
            game.AddCoins(1000000);
            var towers = System.Array.FindAll(game.Balance.towers, t => game.IsTowerUnlocked(t.id));
            for (int i = 0; i < game.Spots.Count; i++)
            {
                game.Select(i);
                Click("Build_" + towers[i % towers.Length].id);
                for (int u = 0; u < 3; u++) Click("UpgradeButton");
            }
            game.Deselect();
        }

        static void OpenLevel(int number)
        {
            Click("Level_" + number);
            Click("PlayButton");
            DismissIntro();
        }

        // Missions that bring something new open with a card that pauses the game.
        static void DismissIntro()
        {
            for (int i = 0; i < 5; i++)
            {
                var ok = GameObject.Find("IntroOk");
                if (ok == null) return;
                ok.GetComponent<Button>().onClick.Invoke();
            }
        }

        [UnityTest]
        public IEnumerator Endless_GeneratesHarderWavesUntilTheBaseFalls()
        {
            yield return LoadScene();
            var game = Game.Instance;
            Click("ModeEndless");
            Assert.IsTrue(game.Endless);
            Assert.AreEqual(GameState.Playing, game.State);
            FortifyAllSpots(game);
            Click("WaveButton");
            Time.timeScale = TimeScale;
            yield return WaitUntil(() => game.WavesStarted >= 6, "six endless waves");
            Assert.AreEqual(GameState.Playing, game.State, "a fully fortified base fell in the first waves");
            Debug.Log($"[RunTests] endless: reached wave {game.WavesStarted}, kills {game.Kills}, lives {game.Lives}");

            // Without towers the base must eventually fall, and the result screen offers a retry.
            game.Select(0);
            for (int i = 0; i < game.Spots.Count; i++) { game.Select(i); game.TrySell(); }
            yield return WaitUntil(() => game.State == GameState.Lost, "the undefended endless base to fall");
            Assert.IsTrue(game.EndlessBest >= 5);
            Click("RetryButton");
            Assert.IsTrue(game.Endless);
            Assert.AreEqual(0, game.WavesStarted);
        }

        [UnityTest]
        public IEnumerator StressMode_Holds200MovingEnemiesWithoutPoolGrowth()
        {
            yield return LoadScene();
            var game = Game.Instance;
            OpenLevel(1);
            Click("StressButton");
            Assert.IsTrue(game.StressMode);

            for (int i = 0; i < 300; i++) yield return null;
            Assert.AreEqual(Game.StressEnemyCount, game.EnemyCount);
            Assert.AreEqual(game.Level.lives, game.Lives, "stress mode must not cost lives");
            Assert.AreEqual(GameState.Playing, game.State);
            Assert.AreEqual(0, game.PoolGrowth, "pools had to allocate during play");
        }

        [UnityTest]
        public IEnumerator Settings_ChangeLanguage_RebuildsTheUi()
        {
            yield return LoadScene();
            Click("SettingsButton");
            Click("Lang_ru");
            yield return null;
            var label = GameObject.Find("ModeEndless").GetComponentInChildren<Text>();
            Assert.AreEqual("БЕСКОНЕЧНО", label.text);
            Assert.IsTrue(GameObject.Find("SettingsPanel") != null, "settings closed after switching language");
            Click("Lang_hy");
            yield return null;
            Assert.AreEqual("ԱՆՎԵՐՋ", GameObject.Find("ModeEndless").GetComponentInChildren<Text>().text);
            Click("Lang_en");
            yield return null;
            Assert.AreEqual("ENDLESS", GameObject.Find("ModeEndless").GetComponentInChildren<Text>().text);
        }

        static void Click(string name)
        {
            var go = GameObject.Find(name);
            Assert.NotNull(go, $"UI object '{name}' not found or not active");
            go.GetComponent<Button>().onClick.Invoke();
        }

        static IEnumerator WaitUntil(System.Func<bool> condition, string what)
        {
            float start = Time.realtimeSinceStartup;
            while (!condition())
            {
                if (Time.realtimeSinceStartup - start > TimeoutSeconds)
                    Assert.Fail($"Timed out waiting for {what}");
                yield return null;
            }
        }
    }
}
