using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public enum ArenaMatchMode { AIvsAI, PlayervsAI }
public enum FighterStyle { Crimson, Cobalt, Emerald, Violet, Gold, Ice }
public enum ArenaThemeChoice { Classic, BlueNeon, GoldNight }

public class ArenaGameApp : MonoBehaviour
{
    [Header("Default selections")]
    public ArenaMatchMode defaultMode = ArenaMatchMode.AIvsAI;
    public ArenaThemeChoice defaultArena = ArenaThemeChoice.Classic;

    private ArenaMatchMode selectedMode;
    private ArenaThemeChoice selectedArena;
    private FighterStyle redStyle = FighterStyle.Crimson;
    private FighterStyle blueStyle = FighterStyle.Cobalt;

    private Transform arenaRoot;
    private FighterStats redStats, blueStats;
    private PlayerFighterController playerController;
    private TMP_Text statusText;
    private Slider redHealth, blueHealth, redStamina, blueStamina;
    private GameObject canvasObject;
    private TMP_Text redChoiceText, blueChoiceText, arenaChoiceText, modeText;
    private bool matchEnded;

    private readonly Color dark = new Color(.035f,.045f,.065f,.96f);
    private readonly Color panel = new Color(.07f,.09f,.13f,.96f);

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        selectedMode = defaultMode;
        selectedArena = defaultArena;
        EnsureEventSystem();
        BuildMenu();
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private void ClearCanvas()
    {
        if (canvasObject != null) Destroy(canvasObject);
        canvasObject = null;
    }

    private Canvas CreateCanvas()
    {
        canvasObject = new GameObject("UFC AI Arena UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.matchWidthOrHeight = .5f;
        return canvas;
    }

    private void BuildMenu()
    {
        ClearCanvas();
        Canvas canvas = CreateCanvas();
        Image bg = MakeImage(canvas.transform, "Menu background", Vector2.zero, Vector2.one, dark);
        MakeText(canvas.transform, "AI FIGHT NIGHT", new Vector2(.5f,.88f), new Vector2(1100,110), 76, Color.white);
        MakeText(canvas.transform, "UFC AI ARENA  •  OFFLINE FIGHT SIMULATOR", new Vector2(.5f,.79f), new Vector2(1000,55), 25, new Color(.55f,.78f,1f));

        MakePanel(canvas.transform, new Vector2(.5f,.48f), new Vector2(1250,440));
        MakeText(canvas.transform, "РЕЖИМ ИГРЫ", new Vector2(.5f,.65f), new Vector2(500,48), 30, Color.white);
        modeText = MakeText(canvas.transform, ModeName(), new Vector2(.5f,.58f), new Vector2(600,45), 25, new Color(.75f,.85f,1f));
        MakeButton(canvas.transform, "ИИ  VS  ИИ", new Vector2(.38f,.51f), new Vector2(250,74), () => { selectedMode=ArenaMatchMode.AIvsAI; UpdateMenuLabels(); });
        MakeButton(canvas.transform, "ИГРОК  VS  ИИ", new Vector2(.62f,.51f), new Vector2(280,74), () => { selectedMode=ArenaMatchMode.PlayervsAI; UpdateMenuLabels(); });

        MakeText(canvas.transform, "КРАСНЫЙ УГОЛ", new Vector2(.29f,.39f), new Vector2(350,42), 24, new Color(1f,.55f,.55f));
        redChoiceText = MakeText(canvas.transform, StyleName(redStyle), new Vector2(.29f,.33f), new Vector2(350,45), 26, Color.white);
        MakeButton(canvas.transform, "СМЕНИТЬ", new Vector2(.29f,.26f), new Vector2(210,60), () => { redStyle=NextStyle(redStyle); UpdateMenuLabels(); });

        MakeText(canvas.transform, "СИНИЙ УГОЛ", new Vector2(.5f,.39f), new Vector2(350,42), 24, new Color(.5f,.72f,1f));
        blueChoiceText = MakeText(canvas.transform, StyleName(blueStyle), new Vector2(.5f,.33f), new Vector2(350,45), 26, Color.white);
        MakeButton(canvas.transform, "СМЕНИТЬ", new Vector2(.5f,.26f), new Vector2(210,60), () => { blueStyle=NextStyle(blueStyle); UpdateMenuLabels(); });

        MakeText(canvas.transform, "АРЕНА", new Vector2(.71f,.39f), new Vector2(300,42), 24, new Color(1f,.82f,.45f));
        arenaChoiceText = MakeText(canvas.transform, ArenaName(), new Vector2(.71f,.33f), new Vector2(350,45), 26, Color.white);
        MakeButton(canvas.transform, "СМЕНИТЬ", new Vector2(.71f,.26f), new Vector2(210,60), () => { selectedArena=NextArena(selectedArena); UpdateMenuLabels(); });

        MakeButton(canvas.transform, "НАЧАТЬ БОЙ", new Vector2(.5f,.12f), new Vector2(360,88), StartSelectedMatch);
        MakeText(canvas.transform, "Тестовая сборка • персонажи и анимации созданы примитивами Unity", new Vector2(.5f,.035f), new Vector2(1200,35), 18, new Color(.6f,.64f,.7f));
        UpdateMenuLabels();
    }

    private void UpdateMenuLabels()
    {
        if (modeText) modeText.text = ModeName();
        if (redChoiceText) redChoiceText.text = StyleName(redStyle);
        if (blueChoiceText) blueChoiceText.text = StyleName(blueStyle);
        if (arenaChoiceText) arenaChoiceText.text = ArenaName();
    }

    private string ModeName() => selectedMode == ArenaMatchMode.AIvsAI ? "Два бойца под управлением ИИ" : "Ты управляешь красным бойцом";
    private string ArenaName() => selectedArena == ArenaThemeChoice.Classic ? "Классическая" : selectedArena == ArenaThemeChoice.BlueNeon ? "Blue Neon" : "Gold Night";
    private string StyleName(FighterStyle style) => style.ToString().ToUpperInvariant();

    private FighterStyle NextStyle(FighterStyle style) => (FighterStyle)(((int)style + 1) % 6);
    private ArenaThemeChoice NextArena(ArenaThemeChoice theme) => (ArenaThemeChoice)(((int)theme + 1) % 3);

    private void StartSelectedMatch() => StartMatch(selectedMode);

    private void StartMatch(ArenaMatchMode mode)
    {
        if (arenaRoot != null) Destroy(arenaRoot.gameObject);
        arenaRoot = new GameObject("Runtime Arena").transform;
        ArenaBuilder.Build(arenaRoot, (ArenaTheme)selectedArena);

        redStats = null; blueStats = null; playerController = null; matchEnded = false;
        GameObject red = CreateFighter("RED CORNER", new Vector3(-1.65f,.98f,0), redStyle, arenaRoot);
        GameObject blue = CreateFighter("BLUE CORNER", new Vector3(1.65f,.98f,0), blueStyle, arenaRoot);
        redStats = red.GetComponent<FighterStats>();
        blueStats = blue.GetComponent<FighterStats>();

        FighterAI redAI = red.GetComponent<FighterAI>();
        FighterAI blueAI = blue.GetComponent<FighterAI>();
        if (mode == ArenaMatchMode.AIvsAI)
        {
            redAI.SetOpponent(blue.transform);
            blueAI.SetOpponent(red.transform);
        }
        else
        {
            redAI.enabled = false;
            playerController = red.AddComponent<PlayerFighterController>();
            playerController.SetOpponent(blue.transform);
            blueAI.SetOpponent(red.transform);
        }

        ConfigureCamera(red.transform, blue.transform);
        redStats.KnockedOut += OnFighterOut;
        blueStats.KnockedOut += OnFighterOut;
        BuildMatchUI(mode);
    }

    private GameObject CreateFighter(string fighterName, Vector3 position, FighterStyle style, Transform parent)
    {
        GameObject fighter = new GameObject(fighterName);
        fighter.transform.SetParent(parent, false);
        fighter.transform.position = position;

        Rigidbody rb = fighter.AddComponent<Rigidbody>();
        rb.mass = 75f;
        rb.drag = 2.5f;
        rb.angularDrag = 5f;
        CapsuleCollider capsule = fighter.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0,.02f,0);
        capsule.height = 1.85f;
        capsule.radius = .38f;

        fighter.AddComponent<FighterStats>();
        fighter.AddComponent<FighterMotor>();
        fighter.AddComponent<FighterVisualRig>();
        fighter.AddComponent<ArcadeCombat>();
        fighter.AddComponent<FighterAI>();

        Color primary, trim;
        GetColors(style, out primary, out trim);
        fighter.GetComponent<FighterVisualRig>().Build(primary, trim);
        return fighter;
    }

    private void GetColors(FighterStyle style, out Color primary, out Color trim)
    {
        switch (style)
        {
            case FighterStyle.Crimson: primary=new Color(.75f,.08f,.12f); trim=new Color(.18f,.025f,.035f); break;
            case FighterStyle.Cobalt: primary=new Color(.08f,.28f,.82f); trim=new Color(.025f,.07f,.22f); break;
            case FighterStyle.Emerald: primary=new Color(.08f,.55f,.28f); trim=new Color(.025f,.16f,.08f); break;
            case FighterStyle.Violet: primary=new Color(.48f,.16f,.72f); trim=new Color(.16f,.045f,.25f); break;
            case FighterStyle.Gold: primary=new Color(.88f,.58f,.08f); trim=new Color(.26f,.16f,.025f); break;
            default: primary=new Color(.35f,.78f,.88f); trim=new Color(.06f,.20f,.25f); break;
        }
    }

    private void ConfigureCamera(Transform red, Transform blue)
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
        }
        camera.fieldOfView = 56f;
        camera.transform.position = new Vector3(0,6.2f,-8.5f);
        ArenaCameraRig rig = camera.GetComponent<ArenaCameraRig>();
        if (rig == null) rig = camera.gameObject.AddComponent<ArenaCameraRig>();
        rig.fighterA = red;
        rig.fighterB = blue;
    }

    private void BuildMatchUI(ArenaMatchMode mode)
    {
        ClearCanvas();
        Canvas canvas = CreateCanvas();
        MakeText(canvas.transform, "RED", new Vector2(.16f,.94f), new Vector2(260,42), 25, new Color(1f,.55f,.55f));
        MakeText(canvas.transform, "BLUE", new Vector2(.84f,.94f), new Vector2(260,42), 25, new Color(.5f,.72f,1f));
        redHealth = MakeBar(canvas.transform, new Vector2(.16f,.89f), new Color(.85f,.12f,.14f), 410, 25);
        blueHealth = MakeBar(canvas.transform, new Vector2(.84f,.89f), new Color(.12f,.38f,.95f), 410, 25);
        redStamina = MakeBar(canvas.transform, new Vector2(.16f,.85f), new Color(1f,.78f,.15f), 410, 13);
        blueStamina = MakeBar(canvas.transform, new Vector2(.84f,.85f), new Color(1f,.78f,.15f), 410, 13);
        statusText = MakeText(canvas.transform, "БОЙ НАЧАЛСЯ", new Vector2(.5f,.92f), new Vector2(500,48), 27, Color.white);
        MakeButton(canvas.transform, "ПАУЗА", new Vector2(.92f,.07f), new Vector2(170,58), TogglePause);

        if (mode == ArenaMatchMode.PlayervsAI)
        {
            CreateMoveButton(canvas.transform, "▲", new Vector2(.11f,.26f), Vector2.up);
            CreateMoveButton(canvas.transform, "▼", new Vector2(.11f,.08f), Vector2.down);
            CreateMoveButton(canvas.transform, "◀", new Vector2(.045f,.17f), Vector2.left);
            CreateMoveButton(canvas.transform, "▶", new Vector2(.175f,.17f), Vector2.right);
            MakeButton(canvas.transform, "АТАКА", new Vector2(.88f,.16f), new Vector2(190,100), () => { if(playerController) playerController.Attack(); });
        }
    }

    private void CreateMoveButton(Transform parent, string label, Vector2 anchor, Vector2 direction)
    {
        Button button = MakeButton(parent, label, anchor, new Vector2(85,75), () => {});
        HoldMoveButton hold = button.gameObject.AddComponent<HoldMoveButton>();
        hold.Configure(playerController, direction);
    }

    private void TogglePause()
    {
        if (Time.timeScale > .5f)
        {
            Time.timeScale = 0f;
            ShowPauseOverlay();
        }
        else
        {
            Time.timeScale = 1f;
            BuildMatchUI(playerController == null ? ArenaMatchMode.AIvsAI : ArenaMatchMode.PlayervsAI);
        }
    }

    private void ShowPauseOverlay()
    {
        if (canvasObject == null) return;
        GameObject overlay = MakePanel(canvasObject.transform, new Vector2(.5f,.5f), new Vector2(620,360));
        MakeText(overlay.transform, "ПАУЗА", new Vector2(.5f,.78f), new Vector2(500,70), 46, Color.white);
        MakeButton(overlay.transform, "ПРОДОЛЖИТЬ", new Vector2(.5f,.48f), new Vector2(300,70), TogglePause);
        MakeButton(overlay.transform, "В МЕНЮ", new Vector2(.5f,.22f), new Vector2(300,65), ReturnToMenu);
    }

    private void OnFighterOut(FighterStats loser)
    {
        if (matchEnded) return;
        matchEnded = true;
        if (statusText) statusText.text = loser == redStats ? "ПОБЕДА СИНЕГО УГЛА" : "ПОБЕДА КРАСНОГО УГЛА";
        if (canvasObject != null)
        {
            MakePanel(canvasObject.transform, new Vector2(.5f,.49f), new Vector2(620,220));
            MakeText(canvasObject.transform, statusText.text, new Vector2(.5f,.54f), new Vector2(700,65), 34, Color.white);
            MakeButton(canvasObject.transform, "ЕЩЁ РАЗ", new Vector2(.43f,.40f), new Vector2(220,62), RestartMatch);
            MakeButton(canvasObject.transform, "В МЕНЮ", new Vector2(.57f,.40f), new Vector2(220,62), ReturnToMenu);
        }
    }

    private void RestartMatch()
    {
        Time.timeScale = 1f;
        StartMatch(playerController == null ? ArenaMatchMode.AIvsAI : ArenaMatchMode.PlayervsAI);
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        if (arenaRoot != null) Destroy(arenaRoot.gameObject);
        Camera cam = Camera.main;
        if (cam != null)
        {
            ArenaCameraRig rig = cam.GetComponent<ArenaCameraRig>();
            if (rig != null) Destroy(rig);
        }
        BuildMenu();
    }

    private void Update()
    {
        if (redStats != null)
        {
            SetBar(redHealth, redStats.Health);
            SetBar(redStamina, redStats.Stamina);
        }
        if (blueStats != null)
        {
            SetBar(blueHealth, blueStats.Health);
            SetBar(blueStamina, blueStats.Stamina);
        }
    }

    private void SetBar(Slider slider, float value)
    {
        if (slider != null) slider.value = Mathf.Clamp01(value/100f);
    }

    private Slider MakeBar(Transform parent, Vector2 anchor, Color fillColor, float width, float height)
    {
        GameObject go = new GameObject("Status bar", typeof(RectTransform), typeof(Image), typeof(Slider));
        go.transform.SetParent(parent,false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(width,height);
        Image background = go.GetComponent<Image>();
        background.color = new Color(.035f,.04f,.055f,.95f);
        Slider slider = go.GetComponent<Slider>();
        slider.minValue=0; slider.maxValue=1; slider.value=1;
        slider.transition=Selectable.Transition.None;
        GameObject fill = new GameObject("Fill",typeof(RectTransform),typeof(Image));
        fill.transform.SetParent(go.transform,false);
        RectTransform fr = fill.GetComponent<RectTransform>();
        fr.anchorMin=Vector2.zero; fr.anchorMax=Vector2.one;
        fr.offsetMin=Vector2.zero; fr.offsetMax=Vector2.zero;
        fill.GetComponent<Image>().color=fillColor;
        slider.fillRect=fr;
        return slider;
    }

    private GameObject MakePanel(Transform parent, Vector2 anchor, Vector2 size)
    {
        GameObject panelObject = new GameObject("Panel",typeof(RectTransform),typeof(Image));
        panelObject.transform.SetParent(parent,false);
        RectTransform rt=panelObject.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.sizeDelta=size;
        panelObject.GetComponent<Image>().color=panel;
        return panelObject;
    }

    private Image MakeImage(Transform parent, string name, Vector2 min, Vector2 max, Color color)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(Image));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        Image image=go.GetComponent<Image>(); image.color=color; return image;
    }

    private TMP_Text MakeText(Transform parent,string value,Vector2 anchor,Vector2 size,int fontSize,Color color)
    {
        GameObject go=new GameObject("Text - "+value,typeof(RectTransform),typeof(TextMeshProUGUI));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.sizeDelta=size;
        TMP_Text text=go.GetComponent<TMP_Text>();
        text.text=value; text.fontSize=fontSize; text.color=color;
        text.alignment=TextAlignmentOptions.Center;
        text.enableWordWrapping=true;
        return text;
    }

    private Button MakeButton(Transform parent,string label,Vector2 anchor,Vector2 size,UnityEngine.Events.UnityAction action)
    {
        GameObject go=new GameObject("Button - "+label,typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.sizeDelta=size;
        Image image=go.GetComponent<Image>();
        image.color=new Color(.12f,.19f,.29f,.98f);
        Button button=go.GetComponent<Button>();
        button.targetGraphic=image;
        button.onClick.AddListener(action);
        ColorBlock colors=button.colors;
        colors.highlightedColor=new Color(.22f,.38f,.55f);
        colors.pressedColor=new Color(.06f,.12f,.2f);
        button.colors=colors;

        TMP_Text text=MakeText(go.transform,label,new Vector2(.5f,.5f),size,23,Color.white);
        text.raycastTarget=false;
        return button;
    }
}
