using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Corehold
{
    // Menu, HUD, build/upgrade panels, pause, result screen and debug overlay, all built from code.
    // Object names (ModeLevels, Level_1, WaveButton, Build_mg, UpgradeButton, ...) are used by the PlayMode tests.
    public sealed class GameUI : MonoBehaviour
    {
        const float RefreshInterval = 0.1f;
        const float Margin = 24f;
        const float HudHeight = 104f;
        const float SideWidth = 620f;
        const int PreviewSlots = 4;
        const float PreviewOffset = 400f, PreviewLabelWidth = 92f, PreviewSlotWidth = 118f;
        const float PreviewWidth = PreviewLabelWidth + PreviewSlots * PreviewSlotWidth;
        static readonly Color ChipColor = new Color(0.07f, 0.1f, 0.16f, 0.82f);
        static readonly Color BubbleColor = new Color(0.16f, 0.21f, 0.31f, 1f);
        static readonly Color Shade = new Color(0f, 0f, 0f, 0.3f);

        Game game;
        GameObject menuRoot, levelInfo, hud, waveBar, buildPanel, towerPanel, resultPanel, pausePanel, debugRoot;
        Text coinsText, livesText, waveText, waveButtonLabel, speedLabel, debugText, stressLabel, previewLabel, endlessBestText;
        Text towerTitle, upgradeLabel, sellLabel, resultTitle, resultStats;
        Image waveButtonImage, waveTimerFill, upgradeImage, towerIcon, towerHeader, resultHeader;
        Button waveButton, nextLevelButton, reviveButton, privacyButton;
        readonly List<Button> buildButtons = new List<Button>();
        readonly List<Text> buildCosts = new List<Text>();
        readonly Image[] towerPips = new Image[4];
        readonly Image[] resultStars = new Image[3];
        readonly StatBar[] statBars = new StatBar[3];
        readonly Image[] previewIcons = new Image[PreviewSlots];
        RectTransform previewRect, waveBarRect;
        readonly Text[] previewCounts = new Text[PreviewSlots];
        readonly List<RectTransform> nodeButtons = new List<RectTransform>();
        readonly List<Image> nodeFaces = new List<Image>();
        readonly List<GameObject> nodeNumbers = new List<GameObject>(), nodeLocks = new List<GameObject>();
        readonly List<GameObject> buildLocks = new List<GameObject>();
        GameObject introPanel;
        Text introKind, introName, introInfo, toastText;
        Image introIcon, introIcon2, introHeader;
        enum IntroKind { Enemy, Tower, Link }
        readonly Queue<(IntroKind kind, string id)> introQueue = new Queue<(IntroKind, string)>();
        // Links: banner when one forms, badges on the build cards, a list in the tower panel.
        Text linkBanner, towerLinks;
        Image linkBannerBack;
        float linkBannerTime;
        const float LinkBannerTime = 2.6f;
        readonly List<GameObject> buildLinkBadges = new List<GameObject>();
        readonly List<Text> buildLinkNames = new List<Text>();
        readonly List<Image> buildLinkBacks = new List<Image>();
        readonly System.Text.StringBuilder linkText = new System.Text.StringBuilder();
        float toastTime;
        const float BarHeight = 236f, CardWidth = 250f;
        readonly List<Image[]> nodeStars = new List<Image[]>();
        RectTransform nodeLayer, currentRing, infoMap;
        Text infoTitle, infoText, infoBoss;
        Image infoHeader;
        readonly Image[] infoStars = new Image[3];
        readonly Image[] infoEnemies = new Image[8];
        int infoLevel;
        readonly List<Image> soundIcons = new List<Image>();
        readonly Dictionary<string, Color> towerColors = new Dictionary<string, Color>();
        float refreshTimer, speed = 1f;
        float maxDamage, maxRate, maxRange;
        bool paused;

        int fpsFrames;
        float fpsTime, fps, worstMs, worstMsWindow;

        // Horizontal bar: current value, plus the next level's value as a lighter ghost.
        sealed class StatBar
        {
            public Image now, next;
            public Text value;
        }

        static GameUI instance;
        static bool listening;
        static GameObject vignetteCanvas;
        GameObject settingsPanel;
        Text resetLabel;
        bool resetArmed;

        // Builds the whole UI. Called again (after tearing the old one down) when the language changes.
        public static GameUI Create(Game game)
        {
            if (!listening)
            {
                listening = true;
                Loc.Changed += Rebuild;
            }
            UIFactory.EnsureEventSystem();
            // Soft dark edges over the 3D view, under all UI.
            var back = UIFactory.CreateCanvas("Vignette", 0);
            var vignette = UIFactory.Fill("Vignette", back.transform).gameObject.AddComponent<Image>();
            vignette.sprite = Art.Vignette;
            vignette.raycastTarget = false;
            Object.Destroy(back.GetComponent<GraphicRaycaster>());
            vignetteCanvas = back.gameObject;
            var canvas = UIFactory.CreateCanvas("UI", 10);
            var ui = canvas.gameObject.AddComponent<GameUI>();
            instance = ui;
            ui.Build(game, canvas.transform);
            return ui;
        }

        static void Rebuild()
        {
            if (instance == null) return;
            var game = instance.game;
            bool settingsOpen = instance.settingsPanel.activeSelf;
            Destroy(instance.gameObject);
            Destroy(vignetteCanvas);
            var ui = Create(game);
            if (settingsOpen) ui.settingsPanel.SetActive(true);
        }

        void OnDestroy()
        {
            if (game == null) return;
            game.StateChanged -= OnStateChanged;
            game.SelectionChanged -= Refresh;
            game.LinkFormed -= OnLinkFormed;
        }

        void Build(Game g, Transform canvas)
        {
            game = g;
            string[] palette = { "4EA8FF", "FF8A3D", "FF5C7A", "FFB13D", "8FE3FF", "B08A5A", "C9D36A", "7FD8E8" };
            for (int i = 0; i < game.Balance.towers.Length; i++)
            {
                var t = game.Balance.towers[i];
                towerColors[t.id] = Art.Hex(palette[i % palette.Length]);
                maxDamage = Mathf.Max(maxDamage, Formulas.TowerDamage(t, t.maxLevel));
                maxRate = Mathf.Max(maxRate, Formulas.TowerFireRate(t, t.maxLevel));
                maxRange = Mathf.Max(maxRange, Formulas.TowerRange(t, t.maxLevel));
            }

            var safe = UIFactory.Fill("SafeArea", canvas);
            safe.gameObject.AddComponent<SafeArea>();

            BuildHud(safe);
            BuildDebug(safe);
            BuildWaveBar(safe);
            BuildBuildPanel(safe);
            BuildTowerPanel(safe);
            BuildPausePanel(canvas);
            BuildResultPanel(canvas);
            BuildIntroPanel(canvas);
            BuildSettings(canvas);
            BuildMenu(canvas);
            settingsPanel.transform.SetAsLastSibling();

            game.StateChanged += OnStateChanged;
            game.SelectionChanged += Refresh;
            game.LinkFormed += OnLinkFormed;
            OnStateChanged();
        }

        // ---------------- HUD ----------------

        void BuildHud(RectTransform root)
        {
            var bar = UIFactory.Rect("Hud", root, new Vector2(0, 1), Vector2.one, new Vector2(0, -Margin - HudHeight), new Vector2(0, -Margin));
            hud = bar.gameObject;

            coinsText = Chip(bar, "CoinChip", Margin + 30, 250, Art.Coin, Art.Palette.Gold);
            livesText = Chip(bar, "LivesChip", Margin + 310, 190, Art.Heart, UIFactory.TextMain);
            waveText = Chip(bar, "WaveChip", Margin + 530, 220, Art.Flag, UIFactory.TextMain);

            var pause = UIFactory.Box("PauseButton", bar, new Vector2(1, 1), new Vector2(-Margin, 0), new Vector2(104, 104));
            UIFactory.Shadow(pause, 12f, 6f);
            UIFactory.IconButton(pause, UIFactory.CardColor, Art.Pause, 44).onClick.AddListener(() => SetPaused(true));

            var speedRt = UIFactory.Box("SpeedButton", bar, new Vector2(1, 1), new Vector2(-Margin - 120, 0), new Vector2(104, 104));
            UIFactory.Shadow(speedRt, 12f, 6f);
            UIFactory.Button(speedRt, UIFactory.CardColor, out speedLabel, "x1", 38).onClick.AddListener(ToggleSpeed);

            SoundButton(bar, "SoundButton", new Vector2(-Margin - 240, 0));

            // "LINK: Crossfire  +25% fire rate" under the HUD row when two towers link up.
            var banner = UIFactory.Box("LinkBanner", bar, new Vector2(0.5f, 0f), new Vector2(0, -24), new Vector2(1000, 84));
            banner.pivot = new Vector2(0.5f, 1f);
            linkBannerBack = UIFactory.Image(banner, ChipColor);
            linkBannerBack.sprite = Art.Pill;
            linkBanner = UIFactory.Text(UIFactory.Rect("Text", banner, Vector2.zero, Vector2.one, new Vector2(30, 0), new Vector2(-30, 0)),
                "", 34, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
            linkBanner.supportRichText = true;
            banner.gameObject.SetActive(false);
        }

        void OnLinkFormed(Link link)
        {
            var c = link.config;
            linkBanner.text = $"<color=#{c.color}>{Loc.F("ui.link_formed", Loc.T("link." + c.id))}</color>   {LinkEffects(c)}";
            linkBannerTime = LinkBannerTime;
            linkBanner.transform.parent.gameObject.SetActive(true);
        }

        // "+25% fire rate, hits set enemies on fire" from a link's numbers.
        static string LinkEffects(LinkConfig c)
        {
            var parts = new List<string>();
            if (c.damage > 0f) parts.Add(Loc.F("link.fx.damage", Mathf.RoundToInt(c.damage * 100f)));
            if (c.rate > 0f) parts.Add(Loc.F("link.fx.rate", Mathf.RoundToInt(c.rate * 100f)));
            if (c.range > 0f) parts.Add(Loc.F("link.fx.range", Mathf.RoundToInt(c.range * 100f)));
            if (c.shatter > 0f) parts.Add(Loc.F("link.fx.shatter", Mathf.RoundToInt(c.shatter * 100f)));
            if (c.chain > 0) parts.Add(Loc.F("link.fx.chain", c.chain));
            if (c.ignite > 0f) parts.Add(Loc.T("link.fx.ignite"));
            if (c.chill > 0f) parts.Add(Loc.T("link.fx.chill"));
            if (c.hitsAir) parts.Add(Loc.T("link.fx.air"));
            return string.Join(", ", parts);
        }

        void UpdateLinkBanner()
        {
            if (linkBannerTime <= 0f) return;
            linkBannerTime -= Time.unscaledDeltaTime;
            float a = Mathf.Clamp01(linkBannerTime * 2.5f);
            float pop = 1f + 0.15f * Mathf.Exp(-(LinkBannerTime - linkBannerTime) * 8f);
            var rt = linkBanner.transform.parent;
            rt.localScale = new Vector3(pop, pop, 1f);
            linkBanner.color = new Color(1f, 1f, 1f, a);
            linkBannerBack.color = new Color(ChipColor.r, ChipColor.g, ChipColor.b, ChipColor.a * a);
            if (linkBannerTime <= 0f || game.State != GameState.Playing)
            {
                linkBannerTime = 0f;
                rt.gameObject.SetActive(false);
            }
        }

        // Toggles all audio; every sound button shows the same state.
        void SoundButton(RectTransform parent, string name, Vector2 position)
        {
            var rt = UIFactory.Box(name, parent, new Vector2(1, 1), position, new Vector2(104, 104));
            UIFactory.Shadow(rt, 12f, 6f);
            var b = UIFactory.IconButton(rt, UIFactory.CardColor, Sfx.Muted ? Art.SoundOff : Art.SoundOn, 50);
            soundIcons.Add(rt.Find("Icon").GetComponent<Image>());
            b.onClick.AddListener(() =>
            {
                Sfx.SetMuted(!Sfx.Muted);
                foreach (var icon in soundIcons) icon.sprite = Sfx.Muted ? Art.SoundOff : Art.SoundOn;
            });
        }

        // Shadow + background inside a panel container, so both hide together with it.
        static void PanelFace(RectTransform panel)
        {
            var face = UIFactory.Fill("Face", panel);
            UIFactory.Shadow(face);
            UIFactory.Image(face, UIFactory.PanelColor, true);    // also blocks taps from reaching the map
        }

        // Dark pill with a round icon bubble overlapping its left end, and a value.
        static Text Chip(RectTransform parent, string name, float x, float width, Sprite icon, Color textColor)
        {
            var chip = UIFactory.Box(name, parent, new Vector2(0, 1), new Vector2(x, -10), new Vector2(width, 84));
            UIFactory.Shadow(chip, 12f, 6f);
            UIFactory.Image(chip, ChipColor);
            var bubble = UIFactory.Box("Bubble", chip, new Vector2(0, 0.5f), new Vector2(-30, 0), new Vector2(100, 100));
            UIFactory.Icon(bubble, Art.Disc).color = BubbleColor;
            UIFactory.Icon(UIFactory.Fill("Ring", bubble), Art.Ring).color = new Color(1f, 1f, 1f, 0.35f);
            Centered(UIFactory.Icon(UIFactory.Box("Icon", bubble, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(58, 58)), icon));
            return UIFactory.Text(UIFactory.Rect("Value", chip, Vector2.zero, Vector2.one, new Vector2(82, 0), new Vector2(-14, 0)),
                "", 46, TextAnchor.MiddleLeft, textColor, true);
        }

        static Image Centered(Image img)
        {
            img.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            return img;
        }

        void BuildDebug(RectTransform root)
        {
            var area = UIFactory.Rect("Debug", root, new Vector2(0, 1), Vector2.one, new Vector2(Margin + 8, -Margin - 260), new Vector2(-Margin, -Margin - 130));
            debugRoot = area.gameObject;
            debugText = UIFactory.Text(UIFactory.Rect("DebugText", area, Vector2.zero, new Vector2(0.6f, 1), Vector2.zero, Vector2.zero),
                "", 24, TextAnchor.UpperLeft, new Color(0.85f, 1f, 0.85f, 0.85f));
            debugText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.5f);
            var stress = UIFactory.Button(UIFactory.Box("StressButton", area, new Vector2(1, 1), Vector2.zero, new Vector2(210, 64)),
                new Color(0f, 0f, 0f, 0.45f), out stressLabel, "", 24);
            stress.onClick.AddListener(() => { game.StressMode = !game.StressMode; Refresh(); });
        }

        // Wave button with a countdown bar, then a preview of the next wave's enemies.
        void BuildWaveBar(RectTransform root)
        {
            var bar = UIFactory.Rect("WaveBar", root, new Vector2(0, 1), Vector2.one,
                new Vector2(Margin + 780, -Margin - HudHeight), new Vector2(-Margin - 370, -Margin));
            waveBar = bar.gameObject;

            var rt = UIFactory.Box("WaveButton", bar, new Vector2(0, 1), Vector2.zero, new Vector2(380, HudHeight));
            UIFactory.Shadow(rt, 12f, 6f);
            waveButton = UIFactory.Button(rt, UIFactory.Go, out waveButtonLabel, "", 36);
            waveButtonImage = (Image)waveButton.targetGraphic;
            waveButton.onClick.AddListener(game.StartNextWave);
            var track = UIFactory.Rect("Timer", rt, Vector2.zero, new Vector2(1, 0), new Vector2(26, 16), new Vector2(-26, 26));
            UIFactory.Image(track, new Color(0f, 0f, 0f, 0.3f)).sprite = Art.Pill;
            waveTimerFill = UIFactory.Image(UIFactory.Fill("Fill", track), new Color(1f, 1f, 1f, 0.85f));
            waveTimerFill.sprite = Art.Pixel;
            waveTimerFill.type = Image.Type.Filled;
            waveTimerFill.fillMethod = Image.FillMethod.Horizontal;
            waveButtonLabel.rectTransform.offsetMin = new Vector2(0f, 22f);

            var preview = UIFactory.Box("Preview", bar, new Vector2(0, 1), new Vector2(PreviewOffset, -10), new Vector2(PreviewWidth, 84));
            previewRect = preview;
            waveBarRect = bar;
            UIFactory.Image(preview, ChipColor);
            previewLabel = UIFactory.Text(UIFactory.Rect("Label", preview, Vector2.zero, new Vector2(0, 1), new Vector2(14, 0), new Vector2(86, 0)),
                Loc.T("ui.next"), 22, TextAnchor.MiddleCenter, UIFactory.TextDim);
            for (int i = 0; i < PreviewSlots; i++)
            {
                var slot = UIFactory.Box("Slot" + i, preview, new Vector2(0, 0.5f), new Vector2(PreviewLabelWidth + i * PreviewSlotWidth, 0), new Vector2(112, 76));
                previewIcons[i] = UIFactory.Icon(UIFactory.Box("Icon", slot, new Vector2(0, 0.5f), Vector2.zero, new Vector2(70, 70)), Art.Coin);
                previewCounts[i] = UIFactory.Text(UIFactory.Rect("Count", slot, Vector2.zero, Vector2.one, new Vector2(58, 0), Vector2.zero),
                    "", 26, TextAnchor.LowerLeft, UIFactory.TextMain, true);
            }
        }

        // ---------------- Build and tower panels ----------------

        // Bottom bar of tower cards; scrolls sideways when they do not all fit. Locked towers show when they open.
        void BuildBuildPanel(RectTransform root)
        {
            var panel = UIFactory.Rect("BuildPanel", root, Vector2.zero, new Vector2(1, 0), new Vector2(Margin, Margin), new Vector2(-Margin, Margin + BarHeight));
            buildPanel = panel.gameObject;
            PanelFace(panel);
            var close = UIFactory.IconButton(UIFactory.Box("Close", panel, new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(84, 84)), UIFactory.Bad, Art.Close, 32);
            close.GetComponent<RectTransform>().pivot = new Vector2(1f, 0.5f);
            close.onClick.AddListener(game.Deselect);

            var viewport = UIFactory.Rect("Viewport", panel, Vector2.zero, Vector2.one, new Vector2(14, 12), new Vector2(-116, -12));
            viewport.gameObject.AddComponent<RectMask2D>();
            var towers = game.Balance.towers;
            var content = UIFactory.Rect("Content", viewport, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(towers.Length * (CardWidth + 12f), 0));
            content.pivot = new Vector2(0f, 0.5f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = new Vector2(towers.Length * (CardWidth + 12f), 0f);
            var scroll = panel.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 30f;

            for (int i = 0; i < towers.Length; i++)
            {
                var type = towers[i];
                var id = type.id;
                var card = UIFactory.Rect("Build_" + id, content, Vector2.zero, new Vector2(0, 1), new Vector2(i * (CardWidth + 12f), 0), new Vector2(i * (CardWidth + 12f) + CardWidth, 0));
                var button = UIFactory.Button(card, UIFactory.CardColor, out var label, "", 24);
                label.text = "";
                button.onClick.AddListener(() => game.TryBuild(id));
                buildButtons.Add(button);

                var strip = UIFactory.Rect("Accent", card, new Vector2(0, 1), Vector2.one, new Vector2(18, -12), new Vector2(-18, -6));
                UIFactory.Image(strip, towerColors[id]).sprite = Art.Pill;
                var icon = UIFactory.Box("Icon", card, new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(104, 104));
                icon.pivot = new Vector2(0.5f, 1f);
                UIFactory.Icon(icon, Icons.Tower(id, 0));
                UIFactory.Text(UIFactory.Rect("Name", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(12, 74), new Vector2(-12, 104)),
                    Loc.T("tower." + id), 26, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
                UIFactory.Text(UIFactory.Rect("Role", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(12, 52), new Vector2(-12, 76)),
                    Loc.T("tower." + id + ".role"), 19, TextAnchor.MiddleCenter, towerColors[id]);

                var price = UIFactory.Box("Price", card, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(130, 40));
                price.pivot = new Vector2(0.5f, 0f);
                UIFactory.Image(price, Shade).sprite = Art.Pill;
                UIFactory.Icon(UIFactory.Box("CoinIcon", price, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(34, 34)), Art.Coin);
                buildCosts.Add(UIFactory.Text(UIFactory.Rect("Cost", price, Vector2.zero, Vector2.one, new Vector2(42, 0), new Vector2(-8, 0)),
                    type.cost.ToString(), 30, TextAnchor.MiddleCenter, Art.Palette.Gold, true));

                // Shown when this tower would link with a neighbour of the selected pad.
                var badge = UIFactory.Box("LinkBadge", card, new Vector2(0.5f, 1), new Vector2(0, -4), new Vector2(CardWidth - 16, 38));
                badge.pivot = new Vector2(0.5f, 1f);
                var badgeBack = UIFactory.Image(badge, Color.white);
                badgeBack.sprite = Art.Pill;
                buildLinkBacks.Add(badgeBack);
                buildLinkNames.Add(UIFactory.Text(UIFactory.Fill("Name", badge), "", 22, TextAnchor.MiddleCenter, Art.Hex("10151F"), true));
                buildLinkBadges.Add(badge.gameObject);
                badge.gameObject.SetActive(false);

                // Locked cover: dark veil, padlock and the mission that opens it.
                var veil = UIFactory.Fill("Locked", card);
                UIFactory.Image(veil, new Color(0.05f, 0.07f, 0.1f, 0.8f), false);
                Centered(UIFactory.Icon(UIFactory.Box("Lock", veil, new Vector2(0.5f, 0.5f), new Vector2(0, 28), new Vector2(70, 70)), Art.Lock));
                UIFactory.Text(UIFactory.Rect("Opens", veil, Vector2.zero, new Vector2(1, 0), new Vector2(0, 30), new Vector2(0, 80)),
                    Loc.F("ui.mission", game.Balance.campaign.TowerLevel(id)), 26, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
                buildLocks.Add(veil.gameObject);
            }
        }

        void BuildTowerPanel(RectTransform root)
        {
            var panel = SidePanel("TowerPanel", root, out towerTitle, out towerHeader);
            towerPanel = panel.gameObject;

            var bubble = UIFactory.Box("Bubble", panel, new Vector2(0, 1), new Vector2(26, -108), new Vector2(180, 180));
            UIFactory.Icon(bubble, Art.Disc).color = Shade;
            towerIcon = Centered(UIFactory.Icon(UIFactory.Box("Icon", bubble, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(176, 176)), Art.TowerBase));

            for (int i = 0; i < towerPips.Length; i++)
            {
                var pip = UIFactory.Box("Pip" + i, panel, new Vector2(0, 1), new Vector2(230 + i * 60, -120), new Vector2(48, 48));
                towerPips[i] = UIFactory.Icon(pip, Art.Star);
            }
            string[] names = { Loc.T("ui.damage"), Loc.T("ui.rate"), Loc.T("ui.range") };
            for (int i = 0; i < 3; i++)
                statBars[i] = StatRow(panel, names[i], -196 - i * 64);
            towerLinks = UIFactory.Text(UIFactory.Rect("Links", panel, new Vector2(0, 0), Vector2.one, new Vector2(30, 324), new Vector2(-24, -396)),
                "", 28, TextAnchor.MiddleLeft, UIFactory.TextMain);
            towerLinks.supportRichText = true;

            var upgrade = UIFactory.Button(UIFactory.Rect("UpgradeButton", panel, Vector2.zero, new Vector2(1, 0), new Vector2(24, 172), new Vector2(-24, 310)),
                UIFactory.Go, out upgradeLabel, "", 38);
            upgradeImage = (Image)upgrade.targetGraphic;
            upgrade.onClick.AddListener(() => game.TryUpgrade());
            var sell = UIFactory.Button(UIFactory.Rect("SellButton", panel, Vector2.zero, new Vector2(1, 0), new Vector2(24, 24), new Vector2(-24, 146)),
                UIFactory.Bad, out sellLabel, "", 32);
            sell.onClick.AddListener(() => game.TrySell());
        }

        StatBar StatRow(RectTransform panel, string name, float y)
        {
            var row = UIFactory.Rect(name, panel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(230, y - 50), new Vector2(-24, y));
            UIFactory.Text(UIFactory.Rect("Label", row, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(120, 0)),
                name, 26, TextAnchor.MiddleLeft, UIFactory.TextDim);
            var track = UIFactory.Rect("Track", row, Vector2.zero, Vector2.one, new Vector2(124, 14), new Vector2(-96, -14));
            UIFactory.Image(track, new Color(0f, 0f, 0f, 0.35f)).sprite = Art.Pill;
            return new StatBar
            {
                next = FillBar(track, "Next", new Color(0.24f, 0.86f, 0.59f, 0.6f)),
                now = FillBar(track, "Now", Art.Palette.Gold),
                value = UIFactory.Text(UIFactory.Rect("Value", row, new Vector2(1, 0), Vector2.one, new Vector2(-90, 0), Vector2.zero),
                    "", 26, TextAnchor.MiddleRight, UIFactory.TextMain),
            };
        }

        static Image FillBar(RectTransform track, string name, Color color)
        {
            var img = UIFactory.Image(UIFactory.Rect(name, track, Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3)), color);
            img.sprite = Art.Pixel;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            return img;
        }

        // Full-height panel on one side of the screen, below the HUD, with a coloured title strip.
        RectTransform SidePanel(string name, RectTransform root, out Text title, out Image header)
        {
            var panel = UIFactory.Rect(name, root, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            PlaceSidePanel(panel, false);
            PanelFace(panel);
            var strip = UIFactory.Rect("Header", panel, new Vector2(0, 1), Vector2.one, new Vector2(0, -92), Vector2.zero);
            header = UIFactory.Image(strip, new Color(0.2f, 0.27f, 0.4f, 1f));
            header.sprite = Art.Header;
            title = UIFactory.Text(UIFactory.Rect("Title", panel, new Vector2(0, 1), Vector2.one, new Vector2(30, -92), new Vector2(-120, 0)),
                "", 40, TextAnchor.MiddleLeft, UIFactory.TextMain, true);
            var close = UIFactory.IconButton(UIFactory.Box("Close", panel, Vector2.one, new Vector2(-14, -10), new Vector2(78, 72)),
                UIFactory.Bad, Art.Close, 30);
            close.onClick.AddListener(game.Deselect);
            return panel;
        }

        // Panels open on the side away from the selected pad so it stays visible.
        static void PlaceSidePanel(RectTransform panel, bool left)
        {
            float x = left ? 0f : 1f;
            panel.anchorMin = new Vector2(x, 0f);
            panel.anchorMax = new Vector2(x, 1f);
            panel.offsetMin = new Vector2(left ? Margin : -Margin - SideWidth, Margin);
            panel.offsetMax = new Vector2(left ? Margin + SideWidth : -Margin, -Margin - HudHeight - 20f);
        }

        // ---------------- Pause and result ----------------

        // "New enemy" / "New tower" card shown when a mission starts with something new; the game waits behind it.
        void BuildIntroPanel(Transform canvas)
        {
            var card = Overlay("IntroPanel", canvas, out introPanel, 690, out introHeader, 900f);
            introKind = UIFactory.Text(UIFactory.Rect("Kind", card, new Vector2(0, 1), Vector2.one, new Vector2(0, -110), Vector2.zero),
                "", 52, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
            var bubble = UIFactory.Box("Bubble", card, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(230, 230));
            bubble.pivot = new Vector2(0.5f, 1f);
            UIFactory.Icon(bubble, Art.Disc).color = Shade;
            introIcon = Centered(UIFactory.Icon(UIFactory.Box("Icon", bubble, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220, 220)), Art.Coin));
            introIcon2 = Centered(UIFactory.Icon(UIFactory.Box("Icon2", bubble, new Vector2(0.5f, 0.5f), new Vector2(60, -20), new Vector2(170, 170)), Art.Coin));
            introName = UIFactory.Text(UIFactory.Box("Name", card, new Vector2(0.5f, 1), new Vector2(0, -372), new Vector2(760, 60)),
                "", 48, TextAnchor.MiddleCenter, Art.Palette.Gold, true);
            introName.rectTransform.pivot = new Vector2(0.5f, 1f);
            introInfo = UIFactory.Text(UIFactory.Box("Info", card, new Vector2(0.5f, 1), new Vector2(0, -432), new Vector2(840, 96)),
                "", 30, TextAnchor.MiddleCenter, UIFactory.TextMain);
            introInfo.rectTransform.pivot = new Vector2(0.5f, 1f);
            CardButton(card, "IntroOk", Loc.T("ui.got_it"), UIFactory.Go, -552, NextIntro);
            introPanel.SetActive(false);
        }

        void QueueIntros()
        {
            introQueue.Clear();
            var level = game.Level;
            if (game.Endless || level == null) return;
            if (level.newEnemy != null) introQueue.Enqueue((IntroKind.Enemy, level.newEnemy));
            foreach (var t in game.Balance.towers)
                if (level.number > 1 && game.Balance.campaign.TowerLevel(t.id) == level.number) introQueue.Enqueue((IntroKind.Tower, t.id));
            foreach (var l in NewLinks(level.number)) introQueue.Enqueue((IntroKind.Link, l.id));
            NextIntro();
        }

        void NextIntro()
        {
            if (introQueue.Count == 0)
            {
                if (introPanel.activeSelf)
                {
                    introPanel.SetActive(false);
                    Time.timeScale = paused ? 0f : speed;
                }
                return;
            }
            var (kind, id) = introQueue.Dequeue();
            introPanel.SetActive(true);
            Time.timeScale = 0f;
            introIcon.rectTransform.anchoredPosition = Vector2.zero;
            introIcon.rectTransform.sizeDelta = new Vector2(220, 220);
            introIcon2.gameObject.SetActive(kind == IntroKind.Link);
            if (kind == IntroKind.Link)
            {
                // Both towers side by side, the link's name and what it does.
                var c = System.Array.Find(game.Balance.links.combos, x => x.id == id);
                introKind.text = Loc.T("ui.new_link");
                introHeader.color = MeshBuilder.Shade(Art.Hex(c.color), 0.75f);
                introIcon.sprite = Icons.Tower(c.a, 0);
                introIcon.rectTransform.anchoredPosition = new Vector2(-60, 20);
                introIcon.rectTransform.sizeDelta = new Vector2(170, 170);
                introIcon2.sprite = Icons.Tower(c.b, 0);
                introName.text = Loc.T("link." + id);
                introInfo.text = Loc.F("ui.link_pair", Loc.T("tower." + c.a), Loc.T("tower." + c.b), LinkEffects(c)) + "\n" + Loc.T("ui.link_how");
            }
            else if (kind == IntroKind.Enemy)
            {
                var e = game.Balance.Enemy(id);
                introKind.text = Loc.T(e.boss ? "ui.boss_incoming" : "ui.new_enemy");
                introHeader.color = UIFactory.Bad;
                introIcon.sprite = Icons.Enemy(id);
                introName.text = Loc.T("enemy." + id);
                introInfo.text = Loc.T("enemy." + id + ".info");
            }
            else
            {
                var t = game.Balance.Tower(id);
                introKind.text = Loc.T("ui.new_tower");
                introHeader.color = UIFactory.Go;
                introIcon.sprite = Icons.Tower(id, 0);
                introName.text = Loc.T("tower." + id);
                introInfo.text = Loc.T("tower." + id + ".role");
            }
        }

        // Settings: language grid (each name in its own script), sound toggle and a two-tap progress reset.
        void BuildSettings(Transform canvas)
        {
            var card = Overlay("SettingsPanel", canvas, out settingsPanel, 860, out var header, 1240);
            header.color = UIFactory.Primary;
            UIFactory.Text(UIFactory.Rect("Title", card, new Vector2(0, 1), Vector2.one, new Vector2(40, -110), new Vector2(-120, 0)),
                Loc.T("ui.settings"), 56, TextAnchor.MiddleLeft, UIFactory.TextMain, true);
            var close = UIFactory.IconButton(UIFactory.Box("Close", card, Vector2.one, new Vector2(-16, -16), new Vector2(84, 78)), UIFactory.Bad, Art.Close, 32);
            close.onClick.AddListener(() => OpenSettings(false));

            UIFactory.Text(UIFactory.Rect("LanguageLabel", card, new Vector2(0, 1), Vector2.one, new Vector2(40, -170), new Vector2(-40, -120)),
                Loc.T("ui.language"), 32, TextAnchor.MiddleLeft, UIFactory.TextDim);
            var languages = Loc.Languages;
            const int columns = 4;
            for (int i = 0; i < languages.Length; i++)
            {
                var lang = languages[i];
                int col = i % columns, row = i / columns;
                var rt = UIFactory.Box("Lang_" + lang.code, card, new Vector2(0, 1), new Vector2(40 + col * 292, -186 - row * 104), new Vector2(276, 90));
                bool selected = lang.code == Loc.Current.code;
                var b = UIFactory.Button(rt, selected ? UIFactory.Go : UIFactory.CardColor, out var label, lang.name, 30);
                label.font = Loc.FontFor(lang, UIFactory.GameFont);
                label.fontStyle = FontStyle.Normal;
                string code = lang.code;
                b.onClick.AddListener(() => Loc.Set(code));
            }

            float y = -186 - ((languages.Length + columns - 1) / columns) * 104 - 20;
            UIFactory.Text(UIFactory.Rect("SoundLabel", card, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, y - 90), new Vector2(320, y)),
                Loc.T("ui.sound"), 34, TextAnchor.MiddleLeft, UIFactory.TextMain, true);
            var soundRt = UIFactory.Box("SettingsSound", card, new Vector2(0, 1), new Vector2(330, y), new Vector2(240, 90));
            var sound = UIFactory.Button(soundRt, Sfx.Muted ? UIFactory.CardColor : UIFactory.Go, out var soundLabel, Loc.T(Sfx.Muted ? "ui.off" : "ui.on"), 32);
            sound.onClick.AddListener(() =>
            {
                Sfx.SetMuted(!Sfx.Muted);
                soundLabel.text = Loc.T(Sfx.Muted ? "ui.off" : "ui.on");
                ((Image)sound.targetGraphic).color = Sfx.Muted ? UIFactory.CardColor : UIFactory.Go;
                foreach (var icon in soundIcons) icon.sprite = Sfx.Muted ? Art.SoundOff : Art.SoundOn;
            });

            var resetRt = UIFactory.Box("ResetProgress", card, new Vector2(1, 1), new Vector2(-40, y), new Vector2(520, 90));
            var reset = UIFactory.Button(resetRt, UIFactory.Bad, out resetLabel, Loc.T("ui.reset"), 30);
            reset.onClick.AddListener(() =>
            {
                if (!resetArmed)
                {
                    resetArmed = true;
                    resetLabel.text = Loc.T("ui.reset_confirm");
                    resetLabel.fontSize = 22;
                    return;
                }
                Progress.ResetAll();
                OpenSettings(false);
                game.ShowMenu();
                Toast(Loc.T("ui.reset_done"));
            });
            // GDPR: a way to change the ad consent later (only shown where UMP says it is required).
            var privacyRt = UIFactory.Box("PrivacyButton", card, new Vector2(0, 1), new Vector2(40, y - 110), new Vector2(530, 90));
            privacyButton = UIFactory.Button(privacyRt, UIFactory.CardColor, out _, Loc.T("ui.privacy"), 30);
            privacyButton.onClick.AddListener(Ads.ShowPrivacyOptions);
            settingsPanel.SetActive(false);
        }

        void OpenSettings(bool on)
        {
            settingsPanel.SetActive(on);
            privacyButton.gameObject.SetActive(Ads.PrivacyOptionsRequired);
            resetArmed = false;
            resetLabel.text = Loc.T("ui.reset");
            resetLabel.fontSize = 30;
            if (game.Map != null) game.Map.InputEnabled = !on;
        }

        void BuildPausePanel(Transform canvas)
        {
            var card = Overlay("PausePanel", canvas, out pausePanel, 600, out var header);
            header.color = UIFactory.Primary;
            UIFactory.Text(UIFactory.Rect("Title", card, new Vector2(0, 1), Vector2.one, new Vector2(0, -110), Vector2.zero),
                Loc.T("ui.paused"), 60, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
            CardButton(card, "ResumeButton", Loc.T("ui.resume"), UIFactory.Go, -170, () => SetPaused(false));
            CardButton(card, "PauseRestartButton", Loc.T("ui.restart"), UIFactory.CardColor, -310, () => { SetPaused(false); game.RestartLevel(); });
            CardButton(card, "PauseMenuButton", Loc.T("ui.main_menu"), UIFactory.CardColor, -450, () => { SetPaused(false); game.ShowMenu(); });
        }

        void BuildResultPanel(Transform canvas)
        {
            var card = Overlay("ResultPanel", canvas, out resultPanel, 860, out resultHeader);
            resultTitle = UIFactory.Text(UIFactory.Rect("Title", card, new Vector2(0, 1), Vector2.one, new Vector2(0, -110), Vector2.zero),
                "", 60, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
            for (int i = 0; i < 3; i++)
            {
                float size = i == 1 ? 130f : 100f;
                var star = UIFactory.Box("Star" + i, card, new Vector2(0.5f, 1), new Vector2((i - 1) * 140f, i == 1 ? -140f : -160f), new Vector2(size, size));
                star.pivot = new Vector2(0.5f, 1f);
                resultStars[i] = UIFactory.Icon(star, Art.Star);
            }
            resultStats = UIFactory.Text(UIFactory.Box("Stats", card, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(760, 150)),
                "", 36, TextAnchor.MiddleCenter, UIFactory.TextDim);
            resultStats.rectTransform.pivot = new Vector2(0.5f, 1f);
            // Leaving the result screen is the only place an interstitial may appear (see Ads.BetweenMissions).
            nextLevelButton = CardButton(card, "NextLevelButton", Loc.T("ui.next_level"), UIFactory.Go, -460, () => AfterResult(game.NextLevel));
            // Defeat: same slot as Next. Watch a rewarded ad to continue the fight with a few lives.
            reviveButton = CardButton(card, "ReviveButton", Loc.F("ui.revive", game.Balance.ads.reviveLives), UIFactory.Go, -460, () =>
                Ads.ShowRewarded("revive", game.Revive, () => Toast(Loc.T("ui.ad_unavailable"))));
            UIFactory.Icon(UIFactory.Box("Icon", (RectTransform)reviveButton.transform, new Vector2(0, 0.5f), new Vector2(34, 0), new Vector2(56, 56)), Art.Play)
                .rectTransform.pivot = new Vector2(0f, 0.5f);
            reviveButton.gameObject.SetActive(false);
            CardButton(card, "RetryButton", Loc.T("ui.retry"), UIFactory.Warn, -600, () => AfterResult(game.RestartLevel));
            CardButton(card, "MenuButton", Loc.T("ui.main_menu"), UIFactory.CardColor, -740, () => AfterResult(game.ShowMenu));
        }

        void AfterResult(System.Action next) =>
            Ads.BetweenMissions(game.Endless ? int.MaxValue : game.Level.number, next);

        RectTransform Overlay(string name, Transform canvas, out GameObject root, float cardHeight, out Image header, float cardWidth = 820f)
        {
            var dim = UIFactory.Fill(name, canvas);
            UIFactory.Image(dim, new Color(0.02f, 0.03f, 0.06f, 0.6f), true, false);
            root = dim.gameObject;
            var card = UIFactory.Box("Card", dim, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(cardWidth, cardHeight));
            card.pivot = new Vector2(0.5f, 0.5f);
            UIFactory.Shadow(card, 30f, 16f);
            UIFactory.Image(card, new Color(0.12f, 0.16f, 0.24f, 0.98f));
            header = UIFactory.Image(UIFactory.Rect("Header", card, new Vector2(0, 1), Vector2.one, new Vector2(0, -110), Vector2.zero), UIFactory.Primary);
            header.sprite = Art.Header;
            return card;
        }

        static Button CardButton(RectTransform card, string name, string text, Color color, float y, UnityEngine.Events.UnityAction onClick)
        {
            var rt = UIFactory.Box(name, card, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(600, 112));
            rt.pivot = new Vector2(0.5f, 1f);
            var b = UIFactory.Button(rt, color, out _, text, 42);
            b.onClick.AddListener(onClick);
            return b;
        }

        // ---------------- Main menu ----------------

        // Over the 3D campaign map: title and Endless button on top, one button per mission marker, and a mission card.
        void BuildMenu(Transform canvas)
        {
            var root = UIFactory.Fill("Menu", canvas);
            menuRoot = root.gameObject;

            nodeLayer = UIFactory.Fill("Nodes", root);
            var levels = game.Balance.levels;
            currentRing = UIFactory.Box("Current", nodeLayer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
            currentRing.pivot = new Vector2(0.5f, 0.5f);
            UIFactory.Icon(currentRing, Art.Ring).color = Art.Palette.Gold;
            for (int i = 0; i < levels.Length; i++)
            {
                int index = i;
                var node = UIFactory.Box("Level_" + (i + 1), nodeLayer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 110));
                node.pivot = new Vector2(0.5f, 0.5f);
                bool boss = levels[i].boss != null;
                var face = UIFactory.Icon(node, Art.Disc);
                face.raycastTarget = true;
                nodeFaces.Add(face);
                var button = node.gameObject.AddComponent<Button>();
                button.targetGraphic = face;
                button.onClick.AddListener(() => Sfx.Play(Sounds.Click, 0.5f));
                button.onClick.AddListener(() =>
                {
                    if (game.Map != null && game.Map.Dragged) return;
                    if (game.IsLevelUnlocked(index)) OpenLevelInfo(index);
                    else Toast(Loc.F("ui.locked", index));
                });
                UIFactory.Icon(UIFactory.Fill("Ring", node), Art.Ring).color = new Color(1f, 1f, 1f, 0.8f);
                nodeNumbers.Add(UIFactory.Text(UIFactory.Fill("Number", node), (i + 1).ToString(), i >= 99 ? 40 : 52, TextAnchor.MiddleCenter, UIFactory.TextMain, true).gameObject);
                var padlock = Centered(UIFactory.Icon(UIFactory.Box("Lock", node, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(56, 56)), Art.Lock));
                nodeLocks.Add(padlock.gameObject);

                var stars = new Image[3];
                for (int k = 0; k < 3; k++)
                {
                    var star = UIFactory.Box("Star" + k, node, new Vector2(0.5f, 0f), new Vector2((k - 1) * 38f, -36f + (k == 1 ? -6f : 0f)), new Vector2(40, 40));
                    star.pivot = new Vector2(0.5f, 0.5f);
                    stars[k] = UIFactory.Icon(star, Art.Star);
                }
                nodeStars.Add(stars);
                var name = UIFactory.Text(UIFactory.Box("Name", node, new Vector2(0.5f, 0f), new Vector2(0f, -82f), new Vector2(320, 40)),
                    i == 0 || levels[i].biome != levels[i - 1].biome ? Loc.T("zone." + game.Balance.levels[i].biome.ToString().ToLowerInvariant()) : "", 26, TextAnchor.MiddleCenter, Art.Palette.Gold, true);
                name.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                name.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.7f);
                if (boss)
                {
                    var tag = UIFactory.Box("Boss", node, new Vector2(0.5f, 1f), new Vector2(0f, 26f), new Vector2(120, 40));
                    tag.pivot = new Vector2(0.5f, 0.5f);
                    UIFactory.Image(tag, UIFactory.Bad).sprite = Art.Pill;
                    UIFactory.Text(UIFactory.Fill("Label", tag), Loc.T("ui.boss"), 24, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
                }
                nodeButtons.Add(node);
            }

            // Top bar.
            UIFactory.Image(UIFactory.Rect("TopShade", root, new Vector2(0, 1), Vector2.one, new Vector2(0, -190), Vector2.zero),
                new Color(0.03f, 0.05f, 0.09f, 0.55f), false, false).sprite = Art.Fade;
            var title = UIFactory.Text(UIFactory.Box("Title", root, new Vector2(0, 1), new Vector2(60, -26), new Vector2(900, 100)),
                "BASTION ROAD", 84, // brand name: the same in every language
                TextAnchor.MiddleLeft, UIFactory.TextMain, true);
            title.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.4f);
            UIFactory.Text(UIFactory.Box("Subtitle", root, new Vector2(0, 1), new Vector2(64, -122), new Vector2(700, 44)),
                Loc.T("ui.swipe"), 28, TextAnchor.MiddleLeft, Art.Palette.Gold).gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.6f);

            var endless = UIFactory.Box("ModeEndless", root, new Vector2(1, 1), new Vector2(-Margin - 250, -Margin), new Vector2(430, 120));
            UIFactory.Shadow(endless, 14f, 8f);
            var eb = UIFactory.Button(endless, UIFactory.Warn, out var el, Loc.T("ui.endless"), 44);
            el.alignment = TextAnchor.UpperLeft;
            el.rectTransform.offsetMin = new Vector2(120, 8);
            el.rectTransform.offsetMax = new Vector2(0, -14);
            var badge = UIFactory.Box("Badge", endless, new Vector2(0, 0.5f), new Vector2(18, 5), new Vector2(88, 88));
            UIFactory.Icon(badge, Art.Disc).color = new Color(0f, 0f, 0f, 0.25f);
            Centered(UIFactory.Icon(UIFactory.Box("Icon", badge, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52, 52)), Art.Heart));
            endlessBestText = UIFactory.Text(UIFactory.Rect("Sub", endless, Vector2.zero, Vector2.one, new Vector2(122, 18), new Vector2(-10, -68)),
                "", 24, TextAnchor.UpperLeft, new Color(1f, 1f, 1f, 0.85f));
            eb.onClick.AddListener(game.StartEndless);
            SoundButton(root, "MenuSoundButton", new Vector2(-Margin - 120, -Margin));
            var gear = UIFactory.Box("SettingsButton", root, new Vector2(1, 1), new Vector2(-Margin, -Margin), new Vector2(104, 104));
            UIFactory.Shadow(gear, 12f, 6f);
            UIFactory.IconButton(gear, UIFactory.CardColor, Art.Gear, 54).onClick.AddListener(() => OpenSettings(true));

            toastText = UIFactory.Text(UIFactory.Box("Toast", root, new Vector2(0.5f, 0f), new Vector2(0, 90), new Vector2(900, 70)),
                "", 36, TextAnchor.MiddleCenter, UIFactory.TextMain, true);
            toastText.rectTransform.pivot = new Vector2(0.5f, 0f);
            toastText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.8f);

            BuildLevelInfo(root);
        }

        void Toast(string message)
        {
            toastText.text = message;
            toastTime = 2f;
        }

        // Mission card: mini map, stars, numbers, enemy line-up, boss and Play.
        void BuildLevelInfo(RectTransform root)
        {
            var dim = UIFactory.Fill("LevelInfo", root);
            UIFactory.Image(dim, new Color(0.02f, 0.03f, 0.06f, 0.6f), true, false);
            levelInfo = dim.gameObject;
            var card = UIFactory.Box("Card", dim, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1060, 660));
            card.pivot = new Vector2(0.5f, 0.5f);
            UIFactory.Shadow(card, 30f, 16f);
            UIFactory.Image(card, new Color(0.12f, 0.16f, 0.24f, 0.98f), true);
            infoHeader = UIFactory.Image(UIFactory.Rect("Header", card, new Vector2(0, 1), Vector2.one, new Vector2(0, -100), Vector2.zero), UIFactory.Primary);
            infoHeader.sprite = Art.Header;
            infoTitle = UIFactory.Text(UIFactory.Rect("Title", card, new Vector2(0, 1), Vector2.one, new Vector2(36, -100), new Vector2(-120, 0)),
                "", 48, TextAnchor.MiddleLeft, UIFactory.TextMain, true);
            var close = UIFactory.IconButton(UIFactory.Box("Close", card, Vector2.one, new Vector2(-16, -14), new Vector2(80, 72)), UIFactory.Bad, Art.Close, 30);
            close.onClick.AddListener(CloseLevelInfo);

            infoMap = UIFactory.Box("Map", card, new Vector2(0, 1), new Vector2(36, -130), new Vector2(520, 290));

            for (int k = 0; k < 3; k++)
                infoStars[k] = UIFactory.Icon(UIFactory.Box("Star" + k, card, new Vector2(0, 1), new Vector2(600 + k * 70, -130), new Vector2(64, 64)), Art.Star);
            infoText = UIFactory.Text(UIFactory.Rect("Info", card, new Vector2(0, 1), Vector2.one, new Vector2(600, -360), new Vector2(-30, -210)),
                "", 30, TextAnchor.UpperLeft, UIFactory.TextMain);
            infoBoss = UIFactory.Text(UIFactory.Rect("BossLine", card, new Vector2(0, 1), Vector2.one, new Vector2(600, -440), new Vector2(-30, -350)),
                "", 28, TextAnchor.UpperLeft, Art.Hex("FFB08A"), true);

            UIFactory.Text(UIFactory.Rect("EnemiesLabel", card, new Vector2(0, 0), new Vector2(0, 0), new Vector2(36, 150), new Vector2(300, 190)),
                Loc.T("ui.enemies"), 26, TextAnchor.MiddleLeft, UIFactory.TextDim);
            for (int k = 0; k < infoEnemies.Length; k++)
                infoEnemies[k] = UIFactory.Icon(UIFactory.Box("Enemy" + k, card, new Vector2(0, 0), new Vector2(36 + k * 66, 90), new Vector2(62, 62)), Art.Coin);

            var play = UIFactory.Box("PlayButton", card, new Vector2(1, 0), new Vector2(-36, 30), new Vector2(420, 120));
            UIFactory.Shadow(play, 14f, 8f);
            UIFactory.Button(play, UIFactory.Go, out _, Loc.T("ui.play"), 52).onClick.AddListener(() => game.LoadLevel(infoLevel));
            levelInfo.SetActive(false);
        }

        void OpenLevelInfo(int index)
        {
            infoLevel = index;
            var level = game.Balance.levels[index];
            string boss = level.boss;
            infoTitle.text = Loc.F("ui.mission", index + 1) + "  ·  " + Loc.T("zone." + game.Balance.levels[index].biome.ToString().ToLowerInvariant());
            infoHeader.color = boss != null ? MeshBuilder.Shade(UIFactory.Bad, 0.85f) : UIFactory.Primary;
            for (int k = 0; k < 3; k++) infoStars[k].color = k < game.LevelStars[index] ? Art.Palette.Gold : new Color(0f, 0f, 0f, 0.35f);
            infoText.text = Loc.F("ui.waves", level.waves.Length) + "\n" + Loc.F("ui.lives", level.lives) + "\n" + Loc.F("ui.coins_start", level.startCoins);
            var news = new List<string>();
            if (level.newEnemy != null) news.Add(Loc.F("ui.new_enemy_line", Loc.T("enemy." + level.newEnemy)));
            foreach (var t in game.Balance.towers)
                if (game.Balance.campaign.TowerLevel(t.id) == level.number && level.number > 1) news.Add(Loc.F("ui.new_tower_line", Loc.T("tower." + t.id)));
            if (boss != null && boss != level.newEnemy) news.Add(Loc.F("ui.boss_line", Loc.T("enemy." + boss)));
            foreach (var l in NewLinks(level.number)) news.Add(Loc.F("ui.new_link_line", Loc.T("link." + l.id)));
            infoBoss.text = string.Join("\n", news);

            var types = new List<string>();
            foreach (var w in level.waves)
                foreach (var g in w.groups)
                    if (!types.Contains(g.enemy)) types.Add(g.enemy);
            for (int k = 0; k < infoEnemies.Length; k++)
            {
                infoEnemies[k].gameObject.SetActive(k < types.Count);
                if (k < types.Count) infoEnemies[k].sprite = Icons.Enemy(types[k]);
            }

            for (int i = infoMap.childCount - 1; i >= 0; i--) Destroy(infoMap.GetChild(i).gameObject);
            var old = infoMap.GetComponent<Image>();
            if (old != null) DestroyImmediate(old);
            MiniMap(infoMap, level.path, level.spots);

            levelInfo.SetActive(true);
            if (game.Map != null) game.Map.InputEnabled = false;
        }

        // Links that become possible in this mission (both towers available for the first time).
        IEnumerable<LinkConfig> NewLinks(int mission)
        {
            var links = game.Balance.links;
            if (links?.combos == null) yield break;
            foreach (var l in links.combos)
                if (l.Unlock(game.Balance.campaign) == mission) yield return l;
        }

        void CloseLevelInfo()
        {
            levelInfo.SetActive(false);
            if (game.Map != null) game.Map.InputEnabled = true;
        }

        // Keeps the mission buttons glued to their 3D markers while the map scrolls.
        void UpdateNodes()
        {
            var map = game.Map;
            if (map == null || !menuRoot.activeSelf) return;
            var cam = Camera.main;
            int current = System.Array.FindIndex(game.LevelStars, st => st == 0);
            for (int i = 0; i < nodeButtons.Count; i++)
            {
                var screen = cam.WorldToScreenPoint(map.Nodes[i] + new Vector3(0f, 0.3f, 0f));
                bool visible = screen.z > 0f && screen.x > -200f && screen.x < Screen.width + 200f;
                nodeButtons[i].gameObject.SetActive(visible);
                if (!visible) continue;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(nodeLayer, screen, null, out var local);
                nodeButtons[i].anchoredPosition = local;
                if (i == current) currentRing.anchoredPosition = local;
            }
            currentRing.gameObject.SetActive(current >= 0);
            if (toastTime > 0f)
            {
                toastTime -= Time.unscaledDeltaTime;
                toastText.color = new Color(1f, 1f, 1f, Mathf.Clamp01(toastTime * 2f));
            }
            float pulse = 1f + 0.08f * Mathf.Sin(Time.unscaledTime * 4f);
            currentRing.localScale = new Vector3(pulse, pulse, 1f);
        }

        // Grass field with the road, pads and base, scaled into the box.
        static void MiniMap(RectTransform box, Vector2[] road, Vector2[] pads)
        {
            var area = CameraRig.PlayArea;
            var size = box.sizeDelta;
            float scale = Mathf.Min(size.x / area.width, size.y / area.height);
            Vector2 P(Vector2 p) => new Vector2((p.x - area.center.x) * scale, (p.y - area.center.y) * scale);

            UIFactory.Image(box, Art.Hex("5E9A44"));
            box.GetComponent<Image>().raycastTarget = false;
            for (int i = 0; i < road.Length - 1; i++)
            {
                var a = road[i];
                var b = road[i + 1];
                if (i == 0) a = Vector2.MoveTowards(b, a, Mathf.Min((a - b).magnitude, b.x - area.xMin));   // entrance stays inside the box
                var pa = P(a);
                var pb = P(b);
                foreach (var (width, color) in new[] { (0.95f * scale + 6f, Art.Hex("85663F")), (0.95f * scale, Art.Hex("D2AE76")) })
                {
                    var seg = UIFactory.Box("Road", box, new Vector2(0.5f, 0.5f), (pa + pb) * 0.5f, new Vector2((pb - pa).magnitude + width, width));
                    seg.pivot = new Vector2(0.5f, 0.5f);
                    seg.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(pb.y - pa.y, pb.x - pa.x) * Mathf.Rad2Deg);
                    UIFactory.Image(seg, color, false, false);
                }
            }
            foreach (var pad in pads)
            {
                var dot = UIFactory.Box("Pad", box, new Vector2(0.5f, 0.5f), P(pad), new Vector2(0.8f * scale, 0.8f * scale));
                dot.pivot = new Vector2(0.5f, 0.5f);
                UIFactory.Icon(dot, Art.Disc).color = new Color(0.85f, 0.88f, 0.9f, 0.95f);
            }
            var hq = UIFactory.Box("Base", box, new Vector2(0.5f, 0.5f), P(road[road.Length - 1]), new Vector2(1.9f * scale, 1.9f * scale));
            hq.pivot = new Vector2(0.5f, 0.5f);
            UIFactory.Icon(hq, Art.Headquarters);
        }

        // ---------------- State ----------------

        void OnStateChanged()
        {
            var s = game.State;
            menuRoot.SetActive(s == GameState.Menu);
            if (s == GameState.Menu)
            {
                CloseLevelInfo();
                endlessBestText.text = game.EndlessBest > 0 ? Loc.F("ui.endless_best", game.EndlessBest) : Loc.T("ui.endless_sub");
                toastText.text = "";
                for (int i = 0; i < nodeStars.Count; i++)
                {
                    bool open = game.IsLevelUnlocked(i);
                    nodeFaces[i].color = !open ? UIFactory.DisabledColor : game.Balance.levels[i].boss != null ? UIFactory.Bad : UIFactory.Primary;
                    nodeNumbers[i].SetActive(open);
                    nodeLocks[i].SetActive(!open);
                    for (int k = 0; k < 3; k++)
                    {
                        nodeStars[i][k].gameObject.SetActive(open);
                        nodeStars[i][k].color = k < game.LevelStars[i] ? Art.Palette.Gold : new Color(0f, 0f, 0f, 0.45f);
                    }
                }
            }
            if (s != GameState.Menu && settingsPanel.activeSelf) OpenSettings(false);
            hud.SetActive(s != GameState.Menu);
            debugRoot.SetActive(s != GameState.Menu && Debug.isDebugBuild); // fps/stress overlay: editor and development builds only
            resultPanel.SetActive(s == GameState.Won || s == GameState.Lost);
            pausePanel.SetActive(false);
            paused = false;
            if (s != GameState.Playing) speed = 1f;
            if (s != GameState.Playing) { introQueue.Clear(); introPanel.SetActive(false); }
            else if (game.WavesStarted == 0 && !introPanel.activeSelf) QueueIntros();

            if (s == GameState.Won || s == GameState.Lost)
            {
                bool won = s == GameState.Won;
                if (game.Endless)
                {
                    int survived = Mathf.Max(0, game.WavesStarted - 1);
                    resultTitle.text = Loc.T("ui.base_destroyed");
                    resultHeader.color = UIFactory.Warn;
                    for (int i = 0; i < 3; i++) resultStars[i].color = new Color(0f, 0f, 0f, 0.35f);
                    resultStats.text = Loc.T("ui.endless") + "\n" + Loc.F("ui.endless_stats", survived, game.Kills, game.EndlessBest);
                    nextLevelButton.gameObject.SetActive(false);
                }
                else
                {
                    bool last = game.LevelIndex == game.Balance.levels.Length - 1;
                    resultTitle.text = Loc.T(won ? (last ? "ui.campaign_complete" : "ui.victory") : "ui.base_destroyed");
                    resultHeader.color = won ? UIFactory.Go : UIFactory.Bad;
                    int stars = won ? game.StarsFor(game.Lives, game.Level.lives) : 0;
                    for (int i = 0; i < 3; i++)
                        resultStars[i].color = i < stars ? Art.Palette.Gold : new Color(0f, 0f, 0f, 0.35f);
                    resultStats.text = Loc.F("ui.mission", game.Level.number) + "\n" + Loc.F("ui.result_stats", game.WavesStarted, game.WaveCount, game.Kills, game.Lives);
                    nextLevelButton.gameObject.SetActive(won);
                }
            }
            Refresh();
        }

        void ToggleSpeed()
        {
            speed = speed > 1f ? 1f : 2f;
            if (!paused) Time.timeScale = speed;
            Refresh();
        }

        void SetPaused(bool on)
        {
            paused = on;
            pausePanel.SetActive(on);
            Time.timeScale = on ? 0f : speed;
        }

        void Update()
        {
            UpdateFps();
            UpdateNodes();
            UpdateLinkBanner();
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer >= RefreshInterval) Refresh();
        }

        void Refresh()
        {
            refreshTimer = 0f;
            bool playing = game.State == GameState.Playing;
            var sel = game.Selected;
            buildPanel.SetActive(playing && sel != null && sel.tower == null);
            towerPanel.SetActive(playing && sel != null && sel.tower != null);
            waveBar.SetActive(playing);
            if (sel != null)
            {
                // Side panels cover about a third of the screen: open them on the half without the pad.
                bool left = sel.position.x > 0f;
                PlaceSidePanel((RectTransform)towerPanel.transform, left);
            }
            reviveButton.gameObject.SetActive(game.CanRevive && Ads.RewardedReady);
            if (game.Level == null) return;

            coinsText.text = game.Coins.ToString();
            livesText.text = game.Lives.ToString();
            waveText.text = game.Endless ? game.WavesStarted.ToString() : $"{game.WavesStarted}/{game.WaveCount}";
            speedLabel.text = speed > 1f ? "x2" : "x1";

            RefreshWaveButton();
            if (buildPanel.activeSelf) RefreshBuildPanel();
            if (towerPanel.activeSelf) RefreshTowerPanel(sel.tower);

            stressLabel.text = game.StressMode ? "Stress: ON" : "Stress: off";
            debugText.text =
                $"FPS {fps:0}  worst {worstMs:0.0} ms\n" +
                $"Enemies {game.EnemyCount}  Shots {game.ProjectileCount}" +
                (game.PoolGrowth > 0 ? $"\nPool grew +{game.PoolGrowth}" : "");
        }

        void RefreshWaveButton()
        {
            bool all = game.WavesStarted >= game.WaveCount;
            waveButton.gameObject.SetActive(!all);
            float delay = game.WavesStarted == 0 ? game.Balance.economy.firstWaveDelay : game.Balance.economy.timeBetweenWaves;
            bool counting = !all && !game.Spawning;
            waveTimerFill.transform.parent.gameObject.SetActive(counting);
            if (counting) waveTimerFill.fillAmount = Mathf.Clamp01(game.NextWaveTimer / Mathf.Max(delay, 0.01f));

            int seconds = Mathf.CeilToInt(game.NextWaveTimer);
            waveButtonLabel.text = game.WavesStarted == 0 ? Loc.F("ui.start", seconds) : game.Spawning ? Loc.T("ui.incoming") : !all ? Loc.F("ui.next_wave", seconds) : "";
            waveButtonImage.color = game.CanStartNextWave ? UIFactory.Go : UIFactory.DisabledColor;

            // What the next wave brings: one icon per enemy type with its count. On narrower screens (16:9) the
            // strip shrinks (down to 80%) and drops slots so it never covers the buttons on the right.
            float avail = waveBarRect.rect.width - PreviewOffset;
            float fit = Mathf.Clamp(avail / PreviewWidth, 0.8f, 1f);
            int slots = Mathf.Clamp(Mathf.FloorToInt((avail / fit - PreviewLabelWidth) / PreviewSlotWidth), 0, PreviewSlots);
            previewRect.localScale = new Vector3(fit, fit, 1f);
            previewRect.sizeDelta = new Vector2(PreviewLabelWidth + slots * PreviewSlotWidth, previewRect.sizeDelta.y);
            previewRect.gameObject.SetActive(slots > 0);
            var next = game.PeekNextWave();
            previewLabel.text = Loc.T(next == null ? "ui.last_wave" : "ui.next");
            int slot = 0;
            if (next != null)
                foreach (var g in next.groups)
                {
                    if (slot >= slots) break;
                    previewIcons[slot].sprite = Icons.Enemy(g.enemy);
                    previewCounts[slot].text = "x" + g.count;
                    previewIcons[slot].transform.parent.gameObject.SetActive(true);
                    slot++;
                }
            for (; slot < PreviewSlots; slot++) previewIcons[slot].transform.parent.gameObject.SetActive(false);
        }

        void RefreshBuildPanel()
        {
            var towers = game.Balance.towers;
            for (int i = 0; i < towers.Length; i++)
            {
                buildLocks[i].SetActive(!game.IsTowerUnlocked(towers[i].id));
                bool can = game.CanBuild(towers[i].id);
                ((Image)buildButtons[i].targetGraphic).color = can ? UIFactory.CardColor : UIFactory.DisabledColor;
                buildCosts[i].color = can ? Art.Palette.Gold : Art.Palette.Danger;
                var link = game.IsTowerUnlocked(towers[i].id) ? game.PreviewLink(game.Selected, towers[i].id) : null;
                buildLinkBadges[i].SetActive(link != null);
                if (link != null)
                {
                    buildLinkNames[i].text = Loc.T("link." + link.id);
                    buildLinkBacks[i].color = Art.Hex(link.color);
                }
            }
        }

        void RefreshTowerPanel(Tower t)
        {
            var type = t.type;
            towerIcon.sprite = Icons.Tower(type.id, t.level);
            towerTitle.text = Loc.T("tower." + type.id);
            towerHeader.color = MeshBuilder.Shade(towerColors[type.id], 0.7f);
            for (int i = 0; i < towerPips.Length; i++)
            {
                towerPips[i].gameObject.SetActive(i <= type.maxLevel);
                towerPips[i].color = i <= t.level ? Art.Palette.Gold : new Color(0f, 0f, 0f, 0.35f);
            }

            bool maxed = t.level >= type.maxLevel;
            int next = maxed ? t.level : t.level + 1;
            SetStat(statBars[0], Formulas.TowerDamage(t, t.level), Formulas.TowerDamage(t, next), maxDamage, "0");
            SetStat(statBars[1], Formulas.TowerFireRate(t, t.level), Formulas.TowerFireRate(t, next), maxRate, "0.0");
            SetStat(statBars[2], Formulas.TowerRange(t, t.level), Formulas.TowerRange(t, next), maxRange, "0.0");
            RefreshTowerLinks(t);

            if (maxed)
            {
                upgradeLabel.text = Loc.T("ui.max_level");
                upgradeImage.color = UIFactory.DisabledColor;
            }
            else
            {
                upgradeLabel.text = $"{Loc.T("ui.upgrade")}   <color=#FFE08A>{Formulas.UpgradeCost(type, t.level)}</color>";
                upgradeImage.color = game.CanUpgrade ? UIFactory.Go : UIFactory.DisabledColor;
            }
            sellLabel.text = $"{Loc.T("ui.sell")}   <color=#FFE08A>+{Formulas.SellValue(t.spent, game.Balance.economy)}</color>";
        }

        // Active links with their effects, or which towers this one can link with.
        void RefreshTowerLinks(Tower t)
        {
            linkText.Clear();
            foreach (var l in t.links)
            {
                if (linkText.Length > 0) linkText.Append('\n');
                linkText.Append("<color=#").Append(l.config.color).Append('>').Append(Loc.T("link." + l.config.id)).Append("</color>  ")
                    .Append(LinkEffects(l.config));
            }
            if (t.links.Count == 0 && game.Balance.links?.combos != null)
            {
                var partners = new List<string>();
                foreach (var c in game.Balance.links.combos)
                    if (c.Has(t.type.id) && game.IsTowerUnlocked(c.Partner(t.type.id)))
                        partners.Add(Loc.T("tower." + c.Partner(t.type.id)));
                if (partners.Count > 0)
                    linkText.Append("<color=#9AA4B2>").Append(Loc.F("ui.links_with", string.Join(", ", partners))).Append("</color>");
            }
            towerLinks.text = linkText.ToString();
        }

        // Bars use a square-root scale so cheap towers still show a visible bar next to the sniper.
        static void SetStat(StatBar bar, float now, float next, float max, string fmt)
        {
            bar.now.fillAmount = Mathf.Sqrt(now / max);
            bar.next.fillAmount = Mathf.Sqrt(next / max);
            bar.value.text = next > now ? $"{now.ToString(fmt)}<color=#3DDC97>+{(next - now).ToString(fmt)}</color>" : now.ToString(fmt);
        }

        void UpdateFps()
        {
            float dt = Time.unscaledDeltaTime;
            fpsFrames++;
            fpsTime += dt;
            worstMsWindow = Mathf.Max(worstMsWindow, dt * 1000f);
            if (fpsTime >= 0.5f)
            {
                fps = fpsFrames / fpsTime;
                worstMs = worstMsWindow;
                fpsFrames = 0;
                fpsTime = 0f;
                worstMsWindow = 0f;
            }
        }
    }
}
