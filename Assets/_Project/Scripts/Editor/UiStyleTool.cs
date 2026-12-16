using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Menu "Spookhuis > UI-stijl toepassen": geeft alle panelen, knoppen en titels de stijl uit Data/UiStyle.asset.
// Speels en rond: een paneel met een dikke lichte rand, glimmende pilknoppen en een lint achter de titel.
// Je kunt dit zo vaak draaien als je wilt. Het verandert alleen vormen, kleuren en lettertypes en voegt
// sierlagen (Vulling, Glans, Lint) één keer toe. Knoppen, hun onClick en alle koppelingen blijven hetzelfde.
// Alleen in de editor (map Editor): dit komt niet in de build.
public static class UiStyleTool
{
    const string StylePath = "Assets/_Project/Data/UiStyle.asset";
    const float PillBorder = 64f;   // rand (px) in UI_Pil.png en UI_Glans.png: de helft van de hoogte
    const float PanelBorder = 48f;  // rand (px) in UI_Paneel.png: de straal van de hoek
    const float ToggleRadius = 14f; // hoekjes van een vinkjesvakje

    enum Kind { Primary, Settings, Leave }

    // Welke knop welke kleur krijgt (op naam). Niet in de lijst = hoofdknop.
    static readonly Dictionary<string, Kind> ButtonKinds = new()
    {
        { "Spelen", Kind.Primary }, { "Hervatten", Kind.Primary }, { "Opnieuw", Kind.Primary },
        { "Comfort-instellingen", Kind.Settings }, { "Instellingen", Kind.Settings },
        { "Stoppen", Kind.Leave }, { "Naar hoofdmenu", Kind.Leave }, { "Hoofdmenu", Kind.Leave }, { "Terug", Kind.Leave },
        { "Knop harde piek", Kind.Leave },
    };

    [MenuItem("Spookhuis/UI-stijl toepassen")]
    public static void ApplyAll()
    {
        UiStyle s = AssetDatabase.LoadAssetAtPath<UiStyle>(StylePath);
        if (!s) { Debug.LogError("Geen UiStyle gevonden op " + StylePath); return; }

        EditPrefab("Assets/_Project/Prefabs/UI/Menu.prefab", root => StyleTree(root.transform, s, true));
        EditPrefab("Assets/_Project/Prefabs/UI/EindScherm.prefab", root => StyleTree(root.transform, s, true));
        EditPrefab("Assets/_Project/Prefabs/UI/ComfortPanel.prefab", root => StyleTree(root.transform, s, false));
        EditPrefab("Assets/_Project/Prefabs/UI/InfoPanel.prefab", root => StyleTree(root.transform, s, false));
        EditPrefab("Assets/_Project/Prefabs/Horloge.prefab", root => StyleWatch(root.transform, s));
        StyleOpenScene(s);
        AssetDatabase.SaveAssets();
        Debug.Log("UI-stijl toegepast.");
    }

    static void EditPrefab(string path, System.Action<GameObject> edit)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try { edit(root); PrefabUtility.SaveAsPrefabAsset(root, path); }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    // Alles in een UI-boom: panelen, titels, knoppen, schakelaars, schuiven en gewone tekst.
    static void StyleTree(Transform root, UiStyle s, bool popPanels)
    {
        foreach (Canvas canvas in root.GetComponentsInChildren<Canvas>(true))
        {
            Transform background = canvas.transform.Find("Achtergrond");
            if (background && background.TryGetComponent(out UnityEngine.UI.Image bg)) StylePanel(bg, s);
            if (popPanels && !canvas.GetComponent<UiPop>()) canvas.gameObject.AddComponent<UiPop>();
        }
        foreach (UnityEngine.UI.Button button in root.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            StyleButton(button, s, ButtonKinds.TryGetValue(button.name, out Kind kind) ? kind : Kind.Primary);
        foreach (UnityEngine.UI.Toggle toggle in root.GetComponentsInChildren<UnityEngine.UI.Toggle>(true)) StyleToggle(toggle, s);
        foreach (UnityEngine.UI.Slider slider in root.GetComponentsInChildren<UnityEngine.UI.Slider>(true)) StyleSlider(slider, s);
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.GetComponentInParent<UnityEngine.UI.Button>(true)) continue; // knoptekst: al gedaan
            if (text.name == "Titel") StyleTitle(text, s);
            else StyleBody(text, s);
        }
    }

    // ---------- onderdelen ----------

    static void StylePanel(UnityEngine.UI.Image bg, UiStyle s)
    {
        // De bestaande achtergrond wordt de lichte rand; erin komt een donker vlak.
        SetSliced(bg, s.panel, s.panelRim, PanelBorder / s.panelCornerRadius);
        bg.fillCenter = false; // het midden zie je toch niet (de Vulling ligt erover): niet tekenen scheelt werk op de Quest
        UnityEngine.UI.Image fill = Layer(bg.rectTransform, "Vulling", 0);
        Stretch(fill.rectTransform, s.panelRimWidth);
        SetSliced(fill, s.panel, s.panelFill, PanelBorder / Mathf.Max(1f, s.panelCornerRadius - s.panelRimWidth));
    }

    static void StyleButton(UnityEngine.UI.Button button, UiStyle s, Kind kind)
    {
        Color fillColor = kind == Kind.Settings ? s.settingsFill : kind == Kind.Leave ? s.leaveFill : s.primaryFill;
        Color rimColor = kind == Kind.Settings ? s.settingsRim : kind == Kind.Leave ? s.leaveRim : s.primaryRim;

        var rim = button.GetComponent<UnityEngine.UI.Image>();
        if (!rim) return;
        RectTransform rect = rim.rectTransform;
        PivotToCentre(rect); // dan veert de knop vanuit zijn midden, niet vanaf een rand
        UnityEngine.UI.Image fill = Pill(rim, s, fillColor, rimColor, s.buttonRimWidth);
        rim.raycastTarget = true; // de knop zelf vangt de straal
        // Klikzone iets groter dan de knop: krimpt hij bij het indrukken, dan blijft je straal er toch op.
        float w = rect.rect.width * s.buttonHitPadding, h = rect.rect.height * s.buttonHitPadding;
        rim.raycastPadding = new Vector4(-w, -h, -w, -h);

        // Kleur bij aanwijzen en indrukken op het binnenvlak; het veren doet UiBounce.
        button.targetGraphic = fill;
        button.transition = UnityEngine.UI.Selectable.Transition.ColorTint;
        UnityEngine.UI.ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Color.white;
        colors.selectedColor = Color.white;
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
        button.colors = colors;
        if (!button.GetComponent<UiBounce>()) button.gameObject.AddComponent<UiBounce>();

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label)
        {
            label.transform.SetAsLastSibling(); // tekst boven de sierlagen
            SetFont(label, s.buttonFont, s.buttonMaterial, s.buttonText);
            label.raycastTarget = false; // alleen de knop zelf vangt de straal
            // Alle knoppen dezelfde maat; lange woorden worden kleiner zodat ze passen.
            FitOnOneLine(label, s.buttonRimWidth * 3f, Mathf.Min(s.buttonTextSize, rect.rect.height * 0.45f));
        }
    }

    // Een lint (pil) over bijna de hele breedte van het paneel, met de titel in dikke letters erop.
    // De titel past zich aan het lint aan (niet andersom): in testscenes staan langere titels in hetzelfde paneel.
    static void StyleTitle(TMP_Text title, UiStyle s)
    {
        // De ontworpen maat één keer onthouden: daarna staat autosize aan en is fontSizeMax die maat.
        float designedSize = title.enableAutoSizing ? title.fontSizeMax : title.fontSize;
        SetFont(title, s.titleFont, s.titleMaterial, s.titleText);
        RectTransform t = title.rectTransform;
        RectTransform parent = (RectTransform)t.parent;

        UnityEngine.UI.Image ribbon = GetOrAdd(parent, "Lint");
        // Het lint moet vóór de titel in de lijst staan (dan tekent Unity het eronder). Staat het er al, dan laten we het.
        if (ribbon.transform.GetSiblingIndex() > t.GetSiblingIndex()) ribbon.transform.SetSiblingIndex(t.GetSiblingIndex());
        RectTransform r = ribbon.rectTransform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        Vector2 centre = parent.InverseTransformPoint(t.TransformPoint(t.rect.center));
        r.anchoredPosition = centre - parent.rect.center;
        float height = t.rect.height + 10f;
        float width = parent.rect.width - 2f * s.panelCornerRadius;
        r.sizeDelta = new Vector2(width, height);
        Pill(ribbon, s, s.ribbonFill, s.ribbonRim, s.buttonRimWidth);
        ribbon.raycastTarget = false;

        // De titel precies over het lint, op één regel; te lang = kleiner.
        t.anchorMin = r.anchorMin; t.anchorMax = r.anchorMax; t.pivot = r.pivot;
        t.anchoredPosition = r.anchoredPosition;
        t.sizeDelta = r.sizeDelta;
        FitOnOneLine(title, height * 0.6f, designedSize);
    }

    // Andere pivot, zelfde plek op het scherm.
    static void PivotToCentre(RectTransform rect)
    {
        Vector2 centre = new Vector2(0.5f, 0.5f);
        Vector2 shift = Vector2.Scale(centre - rect.pivot, rect.rect.size);
        rect.pivot = centre;
        rect.anchoredPosition += shift;
    }

    static void StyleBody(TMP_Text text, UiStyle s)
    {
        text.font = s.bodyFont;
        text.fontSharedMaterial = s.bodyFont.material;
        text.color = text.name == "Hint" ? s.hintText : s.bodyText;
    }

    static void StyleToggle(UnityEngine.UI.Toggle toggle, UiStyle s)
    {
        if (toggle.targetGraphic is UnityEngine.UI.Image box)
        {
            SetSliced(box, s.panel, s.toggleBox, PanelBorder / ToggleRadius);
            Outline(box, s.bodyText, 3f);
        }
        if (toggle.graphic is UnityEngine.UI.Image check)
        {
            if (s.check) check.sprite = s.check;
            check.color = s.toggleCheck;
        }
    }

    static void StyleSlider(UnityEngine.UI.Slider slider, UiStyle s)
    {
        Transform track = slider.transform.Find("Background");
        if (track && track.TryGetComponent(out UnityEngine.UI.Image trackImage))
        {
            SetSliced(trackImage, s.pill, s.toggleBox, PillBorder / (trackImage.rectTransform.rect.height * 0.5f));
            Outline(trackImage, s.bodyText, 2f);
        }
        if (slider.fillRect && slider.fillRect.TryGetComponent(out UnityEngine.UI.Image fill))
            SetSliced(fill, s.pill, s.sliderFill, PillBorder / (Mathf.Max(2f, ((RectTransform)fill.transform.parent).rect.height) * 0.5f));
        if (slider.handleRect && slider.handleRect.TryGetComponent(out UnityEngine.UI.Image handle))
        {
            handle.color = s.bodyText;
            Outline(handle, s.toggleBox, 3f);
        }
    }

    // Het horloge: een rond, doorzichtig cyaan hologram.
    static void StyleWatch(Transform root, UiStyle s)
    {
        Transform hologram = root.Find("Hologram");
        if (!hologram) return;
        var bg = hologram.Find("Achtergrond").GetComponent<UnityEngine.UI.Image>();
        SetSliced(bg, s.panel, s.hologramFill, PanelBorder / 36f);
        // Geen Outline: die tekent het hele vlak vier keer extra en maakt het hologram ondoorzichtig.
        var oldOutline = bg.GetComponent<UnityEngine.UI.Outline>();
        if (oldOutline) Object.DestroyImmediate(oldOutline, true);
        UnityEngine.UI.Image rim = Layer(bg.rectTransform, "Rand", 0);
        Stretch(rim.rectTransform, 0f);
        SetSliced(rim, s.ring, s.hologramRim, PanelBorder / 36f);
        var count = hologram.Find("Aantal").GetComponent<TMP_Text>();
        SetFont(count, s.buttonFont, s.buttonMaterial, Color.white);
        var room = hologram.Find("Kamer").GetComponent<TMP_Text>();
        room.font = s.buttonFont; room.fontSharedMaterial = s.buttonFont.material;
        var face = root.Find("Schermtekst/Tekst").GetComponent<TMP_Text>();
        face.font = s.buttonFont; face.fontSharedMaterial = s.buttonFont.material; // donker op het witte scherm, zonder rand
    }

    // Dingen die alleen in de MVP-scene staan: "Gevangen!", het bordje bij de zaklamp en de angstmeter.
    static void StyleOpenScene(UiStyle s)
    {
        Scene scene = SceneManager.GetActiveScene();
        bool changed = false;
        foreach (CatchFeedback feedback in Object.FindObjectsByType<CatchFeedback>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var message = (GameObject)new SerializedObject(feedback).FindProperty("message").objectReferenceValue;
            if (!message) continue;
            var bg = message.transform.Find("Achtergrond").GetComponent<UnityEngine.UI.Image>();
            Pill(bg, s, s.ribbonFill, s.ribbonRim, s.buttonRimWidth);
            bg.raycastTarget = false;
            var text = message.transform.Find("Tekst").GetComponent<TMP_Text>();
            text.transform.SetAsLastSibling();
            SetFont(text, s.titleFont, s.titleMaterial, s.titleText);
            float h = bg.rectTransform.rect.height;
            FitOnOneLine(text, h * 0.5f, h * 0.55f);
            if (!message.GetComponent<UiPop>()) message.AddComponent<UiPop>(); // popt bij elke vangst
            changed = true;
        }
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.gameObject.scene != scene || !t.name.StartsWith("Pak me op")) continue;
            var bg = t.Find("Achtergrond").GetComponent<UnityEngine.UI.Image>();
            Pill(bg, s, s.settingsFill, s.settingsRim, s.buttonRimWidth);
            bg.raycastTarget = false;
            var text = t.Find("Tekst").GetComponent<TMP_Text>();
            text.transform.SetAsLastSibling();
            SetFont(text, s.buttonFont, s.buttonMaterial, s.buttonText);
            float h = bg.rectTransform.rect.height;
            FitOnOneLine(text, h * 0.3f, h * 0.5f);
            changed = true;
        }
        foreach (FearMeter meter in Object.FindObjectsByType<FearMeter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var slider = meter.GetComponentInChildren<UnityEngine.UI.Slider>(true);
            if (!slider) continue;
            var track = slider.transform.Find("Background").GetComponent<UnityEngine.UI.Image>();
            SetSliced(track, s.pill, s.meterTrack, PillBorder / (track.rectTransform.rect.height * 0.5f));
            Outline(track, s.bodyText, 1.5f);
            var fill = slider.fillRect.GetComponent<UnityEngine.UI.Image>();
            SetSliced(fill, s.pill, fill.color, PillBorder / (Mathf.Max(2f, ((RectTransform)fill.transform.parent).rect.height) * 0.5f));
            if (slider.handleRect) slider.handleRect.GetComponent<UnityEngine.UI.Image>().enabled = false; // een meter, geen schuif
            changed = true;
        }
        if (changed) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
    }

    // ---------- bouwstenen ----------

    // Maakt van een Image een pil met rand: de Image zelf is de rand, met een Vulling en een Glans erin.
    static UnityEngine.UI.Image Pill(UnityEngine.UI.Image rim, UiStyle s, Color fillColor, Color rimColor, float rimWidth)
    {
        float height = rim.rectTransform.rect.height;
        SetSliced(rim, s.pill, rimColor, PillBorder / (height * 0.5f));
        UnityEngine.UI.Shadow shadow = rim.GetComponent<UnityEngine.UI.Shadow>();
        if (!shadow) shadow = rim.gameObject.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        shadow.effectDistance = new Vector2(0f, -height * 0.08f);

        UnityEngine.UI.Image fill = Layer(rim.rectTransform, "Vulling", 0);
        Stretch(fill.rectTransform, rimWidth);
        SetSliced(fill, s.pill, fillColor, PillBorder / Mathf.Max(1f, height * 0.5f - rimWidth));

        // Glans: een lichte band over de bovenste helft, zoals bij speelgoed van glimmend plastic.
        UnityEngine.UI.Image gloss = Layer(fill.rectTransform, "Glans", 0);
        RectTransform g = gloss.rectTransform;
        g.anchorMin = new Vector2(0f, 0.5f);
        g.anchorMax = new Vector2(1f, 1f);
        float side = height * 0.2f, top = height * 0.07f;
        g.offsetMin = new Vector2(side, 0f);
        g.offsetMax = new Vector2(-side, -top);
        float glossHeight = (height - 2f * rimWidth) * 0.5f - top;
        SetSliced(gloss, s.gloss, new Color(1f, 1f, 1f, s.glossAlpha), PillBorder / Mathf.Max(1f, glossHeight * 0.5f));
        return fill;
    }

    static void SetSliced(UnityEngine.UI.Image image, Sprite sprite, Color color, float pixelsPerUnitMultiplier)
    {
        image.sprite = sprite;
        image.type = UnityEngine.UI.Image.Type.Sliced;
        image.fillCenter = true;
        image.color = color;
        image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
    }

    static void Outline(UnityEngine.UI.Image image, Color color, float width)
    {
        var outline = image.GetComponent<UnityEngine.UI.Outline>();
        if (!outline) outline = image.gameObject.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(width, -width);
    }

    // Altijd op één regel en binnen de pil: te lang, dan wordt de tekst kleiner. Nooit groter dan maxSize.
    static void FitOnOneLine(TMP_Text text, float sideMargin, float maxSize)
    {
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMax = maxSize;
        text.fontSize = maxSize;
        text.fontSizeMin = Mathf.Min(24f, maxSize);
        text.margin = new Vector4(sideMargin, 0f, sideMargin, 0f);
    }

    static void SetFont(TMP_Text text, TMP_FontAsset font, Material material, Color color)
    {
        text.font = font;
        text.fontSharedMaterial = material;
        text.color = color;
        text.fontStyle = FontStyles.Normal;
    }

    // Een sierlaag als kind (bestaat hij al, dan dezelfde). Vangt nooit de straal.
    static UnityEngine.UI.Image Layer(RectTransform parent, string name, int siblingIndex)
    {
        UnityEngine.UI.Image image = GetOrAdd(parent, name);
        image.transform.SetSiblingIndex(siblingIndex);
        image.raycastTarget = false;
        return image;
    }

    static UnityEngine.UI.Image GetOrAdd(RectTransform parent, string name)
    {
        Transform existing = parent.Find(name);
        GameObject go = existing ? existing.gameObject : new GameObject(name, typeof(RectTransform));
        if (!existing) go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return go.TryGetComponent(out UnityEngine.UI.Image image) ? image : go.AddComponent<UnityEngine.UI.Image>();
    }

    static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
        rect.localScale = Vector3.one;
    }
}
