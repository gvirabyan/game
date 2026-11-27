using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Corehold.Tests
{
    // Renders the game to PNG files in Logs/Screens so visuals can be checked without a phone.
    // Explicit: run with -testFilter Corehold.Tests.ScreenshotTests (needs graphics, so no -nographics).
    [Explicit, Category("Screenshots")]
    public class ScreenshotTests
    {
        const int Width = 1600, Height = 720;

        [UnityTest]
        public IEnumerator CaptureMenuAndLevels()
        {
            SceneManager.LoadScene("Main");
            yield return null;
            yield return null;
            var game = Game.Instance;
            // Match the phone's aspect ratio before anything is laid out.
            var cam = Camera.main;
            cam.aspect = Width / (float)Height;
            game.ShowMenu();
            yield return null;
            Capture("menu");
            GameObject.Find("Level_1").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Capture("level_info");
            GameObject.Find("Close").GetComponent<Button>().onClick.Invoke();
            foreach (var code in new[] { "hy", "ru", "zh" })
            {
                Loc.Set(code);
                yield return null;
                yield return null;
                Capture("menu_" + code);
            }
            GameObject.Find("SettingsButton").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Capture("settings");
            Loc.Set("en");
            yield return null;
            Progress.ResetAll();

            var picks = new[] { 0, 30, 55, 80 };
            for (int level = 0; level < picks.Length; level++)
            {
                game.LoadLevel(picks[level]);
                var ok = GameObject.Find("IntroOk");
                if (ok != null) ok.GetComponent<Button>().onClick.Invoke();
                game.AddCoins(10000);
                for (int i = 0; i < game.Spots.Count; i += 2)
                {
                    game.Select(i);
                    var towers = game.Balance.towers;
                    game.TryBuild(towers[(i / 2 + level * 3) % towers.Length].id);
                    for (int u = 0; u < (i / 2) % 4; u++) game.TryUpgrade();
                }
                game.Select(0);
                game.StartNextWave();
                Time.timeScale = 4f;
                for (int f = 0; f < 120; f++) yield return null;
                Time.timeScale = 1f;
                Capture("level" + (level + 1));
                if (level == 1)
                {
                    game.Select(1);
                    yield return null;
                    Capture("build_panel");
                }
                if (level == 0)
                {
                    game.Deselect();
                    game.Zoom = 2f;
                    yield return null;
                    yield return null;
                    Capture("level1_zoom");
                }
            }
        }

        [UnityTest]
        public IEnumerator CaptureIntroCard()
        {
            Progress.ResetAll();
            SceneManager.LoadScene("Main");
            yield return null;
            yield return null;
            var cam = Camera.main;
            cam.aspect = Width / (float)Height;
            Game.Instance.LoadLevel(4);
            yield return null;
            Capture("intro");
            Time.timeScale = 1f;
        }

        // Links: the intro card of mission 1, a fresh link with its banner, the tower panel, the build badge, a late map.
        [UnityTest]
        public IEnumerator CaptureLinks()
        {
            Progress.ResetAll();
            SceneManager.LoadScene("Main");
            yield return null;
            yield return null;
            var game = Game.Instance;
            Camera.main.aspect = Width / (float)Height;
            game.LoadLevel(0);
            yield return null;
            Capture("links_intro");
            var ok = GameObject.Find("IntroOk");
            if (ok != null) ok.GetComponent<Button>().onClick.Invoke();
            game.AddCoins(5000);

            float r2 = game.Balance.links.range * game.Balance.links.range;
            int a = 0, b = 1;
            for (int i = 0; i < game.Spots.Count; i++)
                for (int j = i + 1; j < game.Spots.Count; j++)
                    if ((game.Spots[i].position - game.Spots[j].position).sqrMagnitude <= r2) { a = i; b = j; i = j = 999; }
            game.Select(a);
            game.TryBuild("mg");
            game.Select(b);
            yield return new WaitForSecondsRealtime(0.2f);
            Capture("links_build_badge");
            game.TryBuild("cannon");
            game.StartNextWave();
            for (int f = 0; f < 30; f++) yield return null;
            Capture("links_formed");
            game.Select(a);
            yield return new WaitForSecondsRealtime(0.2f);
            Capture("links_tower_panel");

            game.LoadLevel(57);
            for (int k = 0; k < 6; k++)
            {
                ok = GameObject.Find("IntroOk");
                if (ok == null) break;
                ok.GetComponent<Button>().onClick.Invoke();
            }
            game.AddCoins(20000);
            var towers = game.Balance.towers;
            for (int i = 0; i < game.Spots.Count; i++)
            {
                game.Select(i);
                game.TryBuild(towers[(i * 3) % towers.Length].id);
                for (int u = 0; u < i % 4; u++) game.TryUpgrade();
            }
            game.Deselect();
            game.StartNextWave();
            Time.timeScale = 2f;
            for (int f = 0; f < 120; f++) yield return null;
            Time.timeScale = 1f;
            Capture("links_late");
        }

        // App Store / Google Play screenshots in Store/screenshots/<set>/NN.png (iPhone 6.7" and 16:9 for Play).
        [UnityTest]
        public IEnumerator CaptureStoreScreenshots()
        {
            foreach (var (set, w, h) in new[] { ("iphone-6.7", 2796, 1290), ("iphone-6.1", 2556, 1179), ("play-16x9", 1920, 1080) })
            {
                Progress.ResetAll();
                SceneManager.LoadScene("Main");
                yield return null;
                yield return null;
                var game = Game.Instance;
                // Lay the UI out at the target resolution for the whole run (not the batch window's size).
                var cam = Camera.main;
                var target = new RenderTexture(w, h, 24) { antiAliasing = 2 };
                cam.targetTexture = target;
                foreach (var c in Object.FindObjectsByType<Canvas>())
                {
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.worldCamera = cam;
                    c.planeDistance = 5f;
                }
                string dir = "Store/screenshots/" + set;
                foreach (var old in Directory.Exists(dir) ? Directory.GetFiles(dir, "*.png") : new string[0]) File.Delete(old);

                // 01-03, 05: battles where linked towers fight (01 just after a link forms, 02 build card with a
                // link badge, 03 a linked tower's panel); 04 the "new link" card; 06 the campaign map.
                var picks = new[] { 6, 33, 58, 84 };
                var shots = new[] { "01", "02", "03", "05" };
                for (int n = 0; n < picks.Length; n++)
                {
                    game.LoadLevel(picks[n]);
                    DismissIntros();
                    int last = BuildLinkedDefence(game, n);
                    game.AddCoins(-(game.Coins - (340 + n * 115))); // a believable purse in the HUD
                    game.StartNextWave();
                    Time.timeScale = 2f;
                    for (int f = 0; f < 100 + n * 15; f++) yield return null;
                    if (game.CanStartNextWave) game.StartNextWave();
                    for (int f = 0; f < 40; f++) yield return null;
                    Time.timeScale = 1f;
                    if (n == 0)
                    {
                        // Build the last tower now, so the link banner and the fresh cable are on screen.
                        game.AddCoins(500);
                        game.Select(last);
                        game.TryBuild(PickLinked(game, game.Spots[last]));
                        game.Deselect();
                        for (int f = 0; f < 12; f++) yield return null;
                    }
                    if (n == 1) SelectPadWithLinkBadge(game);
                    if (n == 2) SelectLinkedTower(game);
                    yield return new WaitForSecondsRealtime(0.15f);
                    StoreCapture(shots[n], target, dir);
                }

                // The card that opens mission 8: flamer arrives with two new links.
                game.LoadLevel(7);
                for (int k = 0; k < 4; k++)
                {
                    yield return null;
                    var kind = GameObject.Find("IntroPanel/Card/Kind")?.GetComponent<Text>();
                    if (kind != null && kind.text == Loc.T("ui.new_link")) break;
                    GameObject.Find("IntroOk")?.GetComponent<Button>().onClick.Invoke();
                }
                yield return null;
                StoreCapture("04", target, dir);
                DismissIntros();

                game.ShowMenu();
                yield return null;
                yield return null;
                StoreCapture("06", target, dir);
                cam.targetTexture = null;
                target.Release();
            }
            Progress.ResetAll();
        }

        static void DismissIntros()
        {
            for (int k = 0; k < 6; k++)
            {
                var ok = GameObject.Find("IntroOk");
                if (ok == null) return;
                ok.GetComponent<Button>().onClick.Invoke();
            }
        }

        // A tower type that links with a built neighbour of this pad, or the next unlocked one in turn.
        static string PickLinked(Game game, BuildSpot spot)
        {
            var towers = System.Array.FindAll(game.Balance.towers, t => game.IsTowerUnlocked(t.id));
            // Prefer a combo that is not on the map yet, so the screenshot shows several kinds of links.
            string fallback = null;
            for (int k = 0; k < towers.Length; k++)
            {
                var t = towers[(k + spot.index) % towers.Length];
                var link = game.PreviewLink(spot, t.id);
                if (link == null) continue;
                bool used = false;
                foreach (var l in game.Links) used |= l.config == link;
                if (!used) return t.id;
                fallback ??= t.id;
            }
            if (fallback != null) return fallback;
            return towers[(spot.index * 5) % towers.Length].id;
        }

        // Fills most pads so that many towers link up; returns a free pad next to a tower (for a later build).
        static int BuildLinkedDefence(Game game, int n)
        {
            game.AddCoins(20000);
            int free = -1;
            for (int i = 0; i < game.Spots.Count; i++)
            {
                if (i % 4 == 3) { if (free < 0) free = i; continue; }  // leave a few pads free
                game.Select(i);
                game.TryBuild(PickLinked(game, game.Spots[i]));
                for (int u = 0; u < (i + n) % 4; u++) game.TryUpgrade();
            }
            game.Deselect();
            for (int i = 0; i < game.Spots.Count; i++)
                if (game.Spots[i].tower == null && System.Array.Exists(game.Balance.towers, t => game.IsTowerUnlocked(t.id) && game.PreviewLink(game.Spots[i], t.id) != null))
                    return i;
            return free < 0 ? 0 : free;
        }

        static void SelectPadWithLinkBadge(Game game)
        {
            game.AddCoins(1000);
            for (int i = 0; i < game.Spots.Count; i++)
                if (game.Spots[i].tower == null && System.Array.Exists(game.Balance.towers, t => game.IsTowerUnlocked(t.id) && game.PreviewLink(game.Spots[i], t.id) != null))
                {
                    game.Select(i);
                    return;
                }
        }

        static void SelectLinkedTower(Game game)
        {
            foreach (var s in game.Spots)
                if (s.tower != null && s.tower.links.Count >= 2) { game.Select(s); return; }
            foreach (var s in game.Spots)
                if (s.tower != null && s.tower.links.Count > 0) { game.Select(s); return; }
        }

        // Renders the camera (already targeting `rt`, canvases in camera space) without the debug overlay.
        static void StoreCapture(string name, RenderTexture rt, string dir)
        {
            var debug = GameObject.Find("Debug");
            if (debug != null) debug.SetActive(false);
            Canvas.ForceUpdateCanvases();
            Camera.main.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            if (debug != null) debug.SetActive(true);
            Directory.CreateDirectory(dir);
            File.WriteAllBytes($"{dir}/{name}.png", tex.EncodeToPNG());
            Object.Destroy(tex);
        }

        static void Capture(string name) => Capture(name, Width, Height, "Logs/Screens");

        // Renders the main camera and every overlay canvas (switched to camera space) into one image.
        static void Capture(string name, int width, int height, string dir)
        {
            var cam = Camera.main;
            var rt = new RenderTexture(width, height, 24) { antiAliasing = 2 };
            var canvases = Object.FindObjectsByType<Canvas>();
            foreach (var c in canvases)
            {
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = 5f;
            }
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = null;
            foreach (var c in canvases) c.renderMode = RenderMode.ScreenSpaceOverlay;

            Directory.CreateDirectory(dir);
            File.WriteAllBytes($"{dir}/{name}.png", tex.EncodeToPNG());
            Object.Destroy(tex);
            rt.Release();
        }
    }
}
