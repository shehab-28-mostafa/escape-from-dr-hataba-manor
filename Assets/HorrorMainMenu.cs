using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Escape from Dr. Hataba Manor - main menu.
//
// Put this on one empty GameObject in a scene called "MainMenu" and add that scene to
// File > Build Settings ABOVE your gameplay scene (MainMenu = index 0, SampleScene = index 1).
// The whole menu is built from code when the scene starts, so there is nothing else to set up.
//
// Works with the new Input System, the old Input Manager, or both (Unity 6).
public class HorrorMainMenu : MonoBehaviour
{
    [Header("Game")]
    [Tooltip("Exact name of the gameplay scene (it must be in Build Settings).")]
    public string gameSceneName = "SampleScene";

    [Tooltip("Tick when the menu object sits inside the gameplay scene itself (one-scene setup). The game stays frozen until Start Game is pressed. Untick to use a separate MainMenu scene.")]
    public bool sameSceneAsGame = true;

    [Header("Optional Assets")]
    public Font customFont;            // e.g. Creepster or Nosifer (import the .ttf, drag it here)
    public Sprite backgroundSprite;    // a dark manor picture
    public AudioClip ambientLoop;
    public AudioClip hoverSound;
    public AudioClip clickSound;

    [Header("Colors")]
    public Color bloodRed = new Color(0.65f, 0.03f, 0.03f, 1f);
    public Color boneWhite = new Color(0.75f, 0.72f, 0.65f, 1f);
    public Color darkGrey = new Color(0.35f, 0.35f, 0.35f, 1f);

    Font font;
    Canvas canvas;
    RectTransform ui;                  // everything except the flicker/fade overlays
    EscapePlayer player;
    EscapeGame gameHud;
    RectTransform mainPanel, optionsPanel, controlsPanel;
    Text titleText;
    Image flickerOverlay, fadeOverlay;
    AudioSource sfxSource;
    Text fullscreenLabel, qualityLabel;
    bool isLoading;

    // ---------------------------------------------------------------- lifecycle

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        font = customFont != null
            ? customFont
            : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);

        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 0.8f);

        if (sameSceneAsGame)
        {
            // Keep the player frozen (its Start, which locks the mouse, will not run until it is enabled)
            player = FindAnyObjectByType<EscapePlayer>();
            if (player != null) player.enabled = false;
        }

        EnsureEventSystem();
        SetupAudio();
        BuildUI();
        ShowPanel(mainPanel);

        StartCoroutine(RemoveGameHud());
        StartCoroutine(TitleFlicker());
        StartCoroutine(Fade(1f, 0f, 2f)); // fade in from black
    }

    void Update()
    {
        // Subtle constant flicker, like a failing lightbulb
        if (flickerOverlay != null)
        {
            float n = Mathf.PerlinNoise(Time.time * 9f, 0.3f);
            flickerOverlay.color = new Color(0f, 0f, 0f, n * 0.18f);
        }

        // Esc goes back to the main panel from Options / Controls
        if (!isLoading && EscapePressed() && !mainPanel.gameObject.activeSelf)
            ShowPanel(mainPanel);
    }

    static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    // ---------------------------------------------------------------- setup

    void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;

        var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        module.AssignDefaultActions();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    void SetupAudio()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        if (ambientLoop != null)
        {
            var amb = gameObject.AddComponent<AudioSource>();
            amb.clip = ambientLoop;
            amb.loop = true;
            amb.volume = 0.6f;
            amb.Play();
        }
    }

    // EscapeGame (from the game scripts) creates itself when the app starts and draws a crosshair and
    // an item list with OnGUI. If the menu is the first scene, that would appear on top of the menu,
    // so it is removed here after one frame (it is created just after the scene loads).
    IEnumerator RemoveGameHud()
    {
        yield return null;
        EscapeGame game = FindAnyObjectByType<EscapeGame>();
        if (game == null) yield break;

        if (sameSceneAsGame)
        {
            gameHud = game;
            game.enabled = false;      // hides the crosshair/HUD until the game starts
        }
        else
        {
            Destroy(game.gameObject);
        }
    }

    // The auto-create above only happens once per app run, so when we load the gameplay scene from the
    // menu we create EscapeGame ourselves. This is static so it survives the menu scene being unloaded.
    static void EnsureGameHud(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= EnsureGameHud;
        EscapeGame.Instance.enabled = true;
    }

    // ---------------------------------------------------------------- UI building

    void BuildUI()
    {
        var canvasGO = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var uiGO = new GameObject("MenuRoot", typeof(RectTransform));
        uiGO.transform.SetParent(canvasGO.transform, false);
        ui = uiGO.GetComponent<RectTransform>();
        Stretch(ui);

        // Background
        Image bg = CreateImage("Background", ui, new Color(0.03f, 0f, 0f, 1f));
        Stretch(bg.rectTransform);
        if (backgroundSprite != null)
        {
            bg.sprite = backgroundSprite;
            bg.color = new Color(0.45f, 0.4f, 0.4f, 1f);
            bg.preserveAspect = false;
        }

        // Vignette (dark edges)
        Image vig = CreateImage("Vignette", ui, Color.white);
        vig.sprite = MakeVignette();
        vig.raycastTarget = false;
        Stretch(vig.rectTransform);

        BuildTitle();

        mainPanel = BuildMainPanel();
        optionsPanel = BuildOptionsPanel();
        controlsPanel = BuildControlsPanel();

        // Flicker + fade overlays go on top of everything
        flickerOverlay = CreateImage("Flicker", canvas.transform, Color.clear);
        flickerOverlay.raycastTarget = false;
        Stretch(flickerOverlay.rectTransform);

        fadeOverlay = CreateImage("Fade", canvas.transform, Color.black);
        fadeOverlay.raycastTarget = false;
        Stretch(fadeOverlay.rectTransform);
    }

    void BuildTitle()
    {
        titleText = CreateText(ui, "<size=48>ESCAPE FROM</size>\nDR. HATABA MANOR", 120, bloodRed, TextAnchor.MiddleCenter);
        RectTransform rt = titleText.rectTransform;
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -70f);
        rt.sizeDelta = new Vector2(0f, 330f);
        titleText.lineSpacing = 0.9f;
        titleText.fontStyle = FontStyle.Bold;

        var outline = titleText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0f, 0f, 1f);
        outline.effectDistance = new Vector2(4f, -4f);

        Text sub = CreateText(ui, "Some doors should stay locked...", 30, darkGrey, TextAnchor.MiddleCenter);
        sub.fontStyle = FontStyle.Italic;
        RectTransform srt = sub.rectTransform;
        srt.anchorMin = new Vector2(0f, 1f);
        srt.anchorMax = new Vector2(1f, 1f);
        srt.pivot = new Vector2(0.5f, 1f);
        srt.anchoredPosition = new Vector2(0f, -400f);
        srt.sizeDelta = new Vector2(0f, 50f);
    }

    RectTransform BuildMainPanel()
    {
        RectTransform p = CreatePanel("MainPanel", new Vector2(0f, -200f), new Vector2(700f, 540f));
        CreateButton(p, "START GAME", StartGame);
        CreateButton(p, "OPTIONS", () => ShowPanel(optionsPanel));
        CreateButton(p, "CONTROLS", () => ShowPanel(controlsPanel));
        CreateButton(p, "QUIT", QuitGame);
        return p;
    }

    RectTransform BuildOptionsPanel()
    {
        RectTransform p = CreatePanel("OptionsPanel", new Vector2(0f, -200f), new Vector2(700f, 540f));

        Text header = CreateText(p, "OPTIONS", 54, boneWhite, TextAnchor.MiddleCenter);
        SetHeight(header.gameObject, 80f);

        Text volLabel = CreateText(p, "VOLUME", 32, darkGrey, TextAnchor.MiddleCenter);
        SetHeight(volLabel.gameObject, 40f);

        CreateSlider(p, AudioListener.volume, v =>
        {
            AudioListener.volume = v;
            PlayerPrefs.SetFloat("MasterVolume", v);
        });

        Button fs = CreateButton(p, "", ToggleFullscreen, 60f);
        fullscreenLabel = fs.GetComponent<MenuButtonHover>().label;
        RefreshFullscreenLabel();

        Button q = CreateButton(p, "", CycleQuality, 60f);
        qualityLabel = q.GetComponent<MenuButtonHover>().label;
        RefreshQualityLabel();

        CreateButton(p, "BACK", () => ShowPanel(mainPanel), 60f);
        return p;
    }

    RectTransform BuildControlsPanel()
    {
        RectTransform p = CreatePanel("ControlsPanel", new Vector2(0f, -200f), new Vector2(900f, 540f));

        Text header = CreateText(p, "CONTROLS", 54, boneWhite, TextAnchor.MiddleCenter);
        SetHeight(header.gameObject, 70f);

        CreateControlRow(p, "W A S D", "Move");
        CreateControlRow(p, "MOUSE", "Look around");
        CreateControlRow(p, "E", "Interact");
        CreateControlRow(p, "F", "Flashlight");
        CreateControlRow(p, "LEFT SHIFT", "Sprint");
        CreateControlRow(p, "ESC", "Close notes and panels");

        CreateButton(p, "BACK", () => ShowPanel(mainPanel), 60f);
        return p;
    }

    void CreateControlRow(RectTransform parent, string key, string action)
    {
        var row = new GameObject("Row_" + key, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        row.GetComponent<LayoutElement>().preferredHeight = 50f;

        var h = row.GetComponent<HorizontalLayoutGroup>();
        h.spacing = 40f;
        h.childAlignment = TextAnchor.MiddleCenter;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        Text k = CreateText(row.transform, "[ " + key + " ]", 38, bloodRed, TextAnchor.MiddleRight);
        k.fontStyle = FontStyle.Bold;
        k.gameObject.AddComponent<LayoutElement>().preferredWidth = 360f;

        Text a = CreateText(row.transform, action, 38, boneWhite, TextAnchor.MiddleLeft);
        a.gameObject.AddComponent<LayoutElement>().preferredWidth = 460f;
    }

    // ---------------------------------------------------------------- widgets

    RectTransform CreatePanel(string name, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup));
        go.transform.SetParent(ui, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        var v = go.GetComponent<VerticalLayoutGroup>();
        v.spacing = 16f;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = false;
        v.childForceExpandHeight = false;
        return rt;
    }

    Button CreateButton(Transform parent, string label, Action onClick, float height = 80f)
    {
        var go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);

        var img = go.GetComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0f); // invisible but still clickable
        var le = go.GetComponent<LayoutElement>();
        le.preferredHeight = height;
        le.preferredWidth = 600f;

        var btn = go.GetComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(() => { PlaySfx(clickSound); onClick(); });

        Text txt = CreateText(go.transform, label, 46, boneWhite, TextAnchor.MiddleCenter);
        Stretch(txt.rectTransform);

        // Little "> <" markers that appear on hover (a separate object, so changing the label text is safe)
        var arrows = new GameObject("Arrows", typeof(RectTransform));
        arrows.transform.SetParent(go.transform, false);
        Stretch(arrows.GetComponent<RectTransform>());

        Text left = CreateText(arrows.transform, ">", 46, bloodRed, TextAnchor.MiddleLeft);
        RectTransform lrt = left.rectTransform;
        lrt.anchorMin = lrt.anchorMax = new Vector2(0f, 0.5f);
        lrt.pivot = new Vector2(0f, 0.5f);
        lrt.anchoredPosition = new Vector2(30f, 0f);
        lrt.sizeDelta = new Vector2(60f, height);

        Text right = CreateText(arrows.transform, "<", 46, bloodRed, TextAnchor.MiddleRight);
        RectTransform rrt = right.rectTransform;
        rrt.anchorMin = rrt.anchorMax = new Vector2(1f, 0.5f);
        rrt.pivot = new Vector2(1f, 0.5f);
        rrt.anchoredPosition = new Vector2(-30f, 0f);
        rrt.sizeDelta = new Vector2(60f, height);

        var hover = go.AddComponent<MenuButtonHover>();
        hover.label = txt;
        hover.arrows = arrows;
        hover.normalColor = boneWhite;
        hover.hoverColor = bloodRed;
        hover.onHover = () => PlaySfx(hoverSound);
        return btn;
    }

    void CreateSlider(Transform parent, float startValue, Action<float> onChanged)
    {
        var go = new GameObject("Slider", typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        var le = go.GetComponent<LayoutElement>();
        le.preferredHeight = 40f;
        le.preferredWidth = 500f;

        // track
        Image track = CreateImage("Track", go.transform, new Color(0.12f, 0.05f, 0.05f, 1f));
        RectTransform trt = track.rectTransform;
        trt.anchorMin = new Vector2(0f, 0.3f);
        trt.anchorMax = new Vector2(1f, 0.7f);
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        // fill
        var fillArea = new GameObject("FillArea", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        var fart = fillArea.GetComponent<RectTransform>();
        fart.anchorMin = new Vector2(0f, 0.3f);
        fart.anchorMax = new Vector2(1f, 0.7f);
        fart.offsetMin = new Vector2(5f, 0f);
        fart.offsetMax = new Vector2(-15f, 0f);

        Image fill = CreateImage("Fill", fillArea.transform, bloodRed);
        fill.rectTransform.anchorMin = new Vector2(0f, 0f);
        fill.rectTransform.anchorMax = new Vector2(0f, 1f);
        fill.rectTransform.sizeDelta = new Vector2(10f, 0f);

        // handle
        var handleArea = new GameObject("HandleArea", typeof(RectTransform));
        handleArea.transform.SetParent(go.transform, false);
        var hart = handleArea.GetComponent<RectTransform>();
        Stretch(hart);
        hart.offsetMin = new Vector2(10f, 0f);
        hart.offsetMax = new Vector2(-10f, 0f);

        Image handle = CreateImage("Handle", handleArea.transform, boneWhite);
        handle.rectTransform.anchorMin = new Vector2(0f, 0f);
        handle.rectTransform.anchorMax = new Vector2(0f, 1f);
        handle.rectTransform.sizeDelta = new Vector2(20f, 0f);

        var slider = go.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = startValue;
        slider.onValueChanged.AddListener(v => onChanged(v));
    }

    Text CreateText(Transform parent, string content, int size, Color color, TextAnchor anchor)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.supportRichText = true;
        t.raycastTarget = false;
        return t;
    }

    Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        return img;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void SetHeight(GameObject go, float h)
    {
        if (!go.TryGetComponent(out LayoutElement le)) le = go.AddComponent<LayoutElement>();
        le.preferredHeight = h;
    }

    static Sprite MakeVignette()
    {
        const int s = 256;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dx = x / (s - 1f) * 2f - 1f;
                float dy = y / (s - 1f) * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, Mathf.SmoothStep(0.35f, 1.25f, d)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }

    // ---------------------------------------------------------------- actions

    void ShowPanel(RectTransform target)
    {
        mainPanel.gameObject.SetActive(target == mainPanel);
        optionsPanel.gameObject.SetActive(target == optionsPanel);
        controlsPanel.gameObject.SetActive(target == controlsPanel);
    }

    void StartGame()
    {
        if (!isLoading) StartCoroutine(StartGameRoutine());
    }

    IEnumerator StartGameRoutine()
    {
        if (sameSceneAsGame)
        {
            isLoading = true;
            PlayerPrefs.Save();
            yield return Fade(0f, 1f, 1.5f);

            ui.gameObject.SetActive(false);                 // menu gone, black screen remains
            if (player != null) player.enabled = true;      // its Start locks the mouse
            yield return Fade(1f, 0f, 1.5f);                // fade into the house

            if (gameHud != null) gameHud.enabled = true;    // crosshair + item list back
            Destroy(canvas.gameObject);
            Destroy(gameObject);                            // also stops the menu music
            yield break;
        }

        if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.LogError("HorrorMainMenu: scene \"" + gameSceneName + "\" is not in File > Build Settings (or the name is wrong).");
            yield break;
        }

        isLoading = true;
        PlayerPrefs.Save();
        yield return Fade(0f, 1f, 1.5f);

        SceneManager.sceneLoaded += EnsureGameHud;
        SceneManager.LoadScene(gameSceneName);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
        RefreshFullscreenLabel();
    }

    void CycleQuality()
    {
        int next = (QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length;
        QualitySettings.SetQualityLevel(next, true);
        RefreshQualityLabel();
    }

    void RefreshFullscreenLabel()
    {
        if (fullscreenLabel != null)
            fullscreenLabel.text = "FULLSCREEN: " + (Screen.fullScreen ? "ON" : "OFF");
    }

    void RefreshQualityLabel()
    {
        if (qualityLabel != null)
            qualityLabel.text = "GRAPHICS: " + QualitySettings.names[QualitySettings.GetQualityLevel()].ToUpper();
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    // ---------------------------------------------------------------- effects

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            fadeOverlay.color = new Color(0f, 0f, 0f, a);
            yield return null;
        }
        fadeOverlay.color = new Color(0f, 0f, 0f, to);
    }

    IEnumerator TitleFlicker()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 5f));
            int flickers = UnityEngine.Random.Range(2, 6);
            for (int i = 0; i < flickers; i++)
            {
                titleText.color = new Color(bloodRed.r, bloodRed.g, bloodRed.b, 0.1f);
                yield return new WaitForSeconds(UnityEngine.Random.Range(0.03f, 0.1f));
                titleText.color = bloodRed;
                yield return new WaitForSeconds(UnityEngine.Random.Range(0.03f, 0.15f));
            }
        }
    }
}
