using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HolidayRun
{
    /// <summary>Prototype interface, built from code: menu, HUD, pause and results.</summary>
    public sealed class GameUI : MonoBehaviour
    {
        private static readonly Color Gold = new Color(1f, 0.78f, 0.25f);
        private static readonly Color Panel = new Color(0.05f, 0.07f, 0.2f, 0.82f);
        private static readonly string[] PowerUpNames = { "מגן", "מגנט", "מהירות", "ניקוד כפול" };
        private static readonly Color[] PowerUpColors =
        {
            new Color(0.3f, 0.75f, 1f), new Color(1f, 0.35f, 0.35f),
            new Color(0.45f, 1f, 0.45f), new Color(0.85f, 0.5f, 1f)
        };

        [SerializeField] private GameManager game;
        [SerializeField] private RunDirector run;

        private Font font;
        private RectTransform root;
        private GameObject menu, hud, pause, results;
        private Text menuStats, score, coins, resultTitle, resultScore, resultDetails;
        private readonly Image[] powerUpBars = new Image[PowerUpController.TypeCount];
        private int shownScore = -1, shownCoins = -1;
        private Rect safeArea;

        private void Awake()
        {
            // Unity's built-in font borrows Hebrew letters from the system, and browsers have none to lend.
            font = Resources.Load<Font>("Heebo");
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform, false);

            root = Stretch(new GameObject("SafeArea", typeof(RectTransform)), transform);
            BuildMenu();
            BuildHud();
            BuildPause();
            BuildResults();
            game.StateChanged += Show;
        }

        private void Start() => Show(game.State);

        private void Update()
        {
            if (safeArea != Screen.safeArea) ApplySafeArea();

            Keyboard keys = Keyboard.current;
            if (keys != null && keys.enterKey.wasPressedThisFrame && !pause.activeSelf) game.StartRun();
            // The Android back button arrives as Escape.
            if (keys != null && keys.escapeKey.wasPressedThisFrame)
            {
                if (game.State == GameState.Playing) game.PauseRun();
                else if (game.State == GameState.Paused) game.ResumeRun();
                else if (game.State == GameState.Results) game.ReturnToMenu();
            }

            if (game.State != GameState.Playing) return;
            // Text is rebuilt only when the number changes.
            if (shownScore != run.Session.Score) score.text = (shownScore = run.Session.Score).ToString("N0");
            if (shownCoins != run.Session.Coins) coins.text = (shownCoins = run.Session.Coins).ToString("N0");
            for (int i = 0; i < powerUpBars.Length; i++)
            {
                float left = run.PowerUps.Fraction((PowerUpType)i);
                powerUpBars[i].transform.parent.gameObject.SetActive(left > 0f);
                powerUpBars[i].rectTransform.anchorMin = new Vector2(1f - left, 0f);
            }
        }

        private void Show(GameState state)
        {
            menu.SetActive(state == GameState.MainMenu);
            hud.SetActive(state == GameState.Playing);
            pause.SetActive(state == GameState.Paused);
            results.SetActive(state == GameState.Results);

            if (state == GameState.MainMenu)
                Set(menuStats, $"שיא: {run.Save.bestScore:N0}   |   מטבעות: {run.Save.coins:N0}");
            if (state != GameState.Results) return;
            Set(resultTitle, run.IsNewBest ? "שיא חדש!" : "סוף הריצה");
            resultScore.text = run.Session.Score.ToString("N0");
            Set(resultDetails, $"מרחק: {Mathf.FloorToInt(run.Session.Distance):N0} מטר   |   מטבעות: {run.Session.Coins:N0}");
        }

        private void BuildMenu()
        {
            menu = Screen_("Menu", false);
            Box(menu, new Vector2(0.5f, 0.78f), new Vector2(960f, 420f));
            Label(menu, "מרוץ החגים", 130, Gold, new Vector2(0.5f, 0.81f));
            Label(menu, "עולם חנוכה", 64, Color.white, new Vector2(0.5f, 0.735f));
            menuStats = Label(menu, "", 44, Color.white, new Vector2(0.5f, 0.69f));
            MakeButton(menu, "שחק", new Vector2(0.5f, 0.2f), new Vector2(560f, 170f), 84, game.StartRun);
            Label(menu, "החליקו לצדדים, למעלה לקפיצה, למטה להתכופפות", 38, Color.white, new Vector2(0.5f, 0.11f));
        }

        private void BuildHud()
        {
            hud = Screen_("HUD", false);
            score = Label(hud, "0", 96, Color.white, new Vector2(0.5f, 0.95f));
            coins = Label(hud, "0", 64, Gold, new Vector2(0.86f, 0.95f));
            MakeButton(hud, "II", new Vector2(0.1f, 0.95f), new Vector2(120f, 120f), 56, game.PauseRun);
            for (int i = 0; i < powerUpBars.Length; i++)
            {
                RectTransform back = Box(hud, new Vector2(0.5f, 0.89f - i * 0.035f), new Vector2(520f, 54f));
                var fill = new GameObject("Fill", typeof(Image));
                Stretch(fill, back);
                powerUpBars[i] = fill.GetComponent<Image>();
                powerUpBars[i].color = PowerUpColors[i] * new Color(1f, 1f, 1f, 0.75f);
                powerUpBars[i].raycastTarget = false;
                Label(back.gameObject, PowerUpNames[i], 36, Color.white, new Vector2(0.5f, 0.5f));
                back.gameObject.SetActive(false);
            }
        }

        private void BuildPause()
        {
            pause = Screen_("Pause", true);
            Label(pause, "הפסקה", 120, Gold, new Vector2(0.5f, 0.68f));
            MakeButton(pause, "המשך", new Vector2(0.5f, 0.5f), new Vector2(560f, 160f), 72, game.ResumeRun);
            MakeButton(pause, "תפריט ראשי", new Vector2(0.5f, 0.38f), new Vector2(560f, 130f), 54, game.ReturnToMenu);
        }

        private void BuildResults()
        {
            results = Screen_("Results", true);
            resultTitle = Label(results, "", 110, Gold, new Vector2(0.5f, 0.74f));
            resultScore = Label(results, "", 180, Color.white, new Vector2(0.5f, 0.63f));
            resultDetails = Label(results, "", 46, Color.white, new Vector2(0.5f, 0.55f));
            MakeButton(results, "עוד ריצה", new Vector2(0.5f, 0.42f), new Vector2(560f, 170f), 76, game.StartRun);
            MakeButton(results, "תפריט ראשי", new Vector2(0.5f, 0.3f), new Vector2(560f, 130f), 54, game.ReturnToMenu);
        }

        private GameObject Screen_(string name, bool dim)
        {
            var screen = new GameObject(name, typeof(RectTransform));
            Stretch(screen, root);
            if (dim) screen.AddComponent<Image>().color = Panel;
            return screen;
        }

        private static RectTransform Stretch(GameObject item, Transform parent)
        {
            var rect = (RectTransform)item.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static RectTransform Box(GameObject parent, Vector2 anchor, Vector2 size)
        {
            var box = new GameObject("Box", typeof(Image));
            var rect = (RectTransform)box.transform;
            rect.SetParent(parent.transform, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            box.GetComponent<Image>().color = Panel;
            box.GetComponent<Image>().raycastTarget = false;
            return rect;
        }

        private Text Label(GameObject parent, string hebrew, int size, Color color, Vector2 anchor)
        {
            var item = new GameObject("Label", typeof(Text));
            var rect = (RectTransform)item.transform;
            rect.SetParent(parent.transform, false);
            rect.anchorMin = rect.anchorMax = anchor;
            var text = item.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            Set(text, hebrew);
            return text;
        }

        private static void Set(Text label, string hebrew) => label.text = HebrewText.Visual(hebrew);

        private void MakeButton(GameObject parent, string hebrew, Vector2 anchor, Vector2 size, int fontSize, UnityAction action)
        {
            RectTransform rect = Box(parent, anchor, size);
            var image = rect.GetComponent<Image>();
            image.color = Gold;
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            // Otherwise Space and Enter would press a button again during play.
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(action);
            Label(rect.gameObject, hebrew, fontSize, new Color(0.08f, 0.1f, 0.3f), new Vector2(0.5f, 0.5f));
        }

        private void ApplySafeArea()
        {
            safeArea = Screen.safeArea;
            var size = new Vector2(Screen.width, Screen.height);
            root.anchorMin = safeArea.min / size;
            root.anchorMax = safeArea.max / size;
        }
    }
}
