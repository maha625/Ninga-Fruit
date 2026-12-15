using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Round "speaker" button (top-right). Clicking it opens a styled panel with
/// two rows: Music and Slicing sounds. Each row has its own icon, an ON/OFF
/// label and a switch. All icons are generated in code (no sprites needed),
/// and everything is created under the existing Canvas.
/// </summary>
public class SoundMenu : MonoBehaviour
{
    // ---------- Palette ----------
    private static readonly Color Dark  = new Color(0.09f, 0.07f, 0.06f, 0.94f);
    private static readonly Color Gold  = new Color(1f, 0.78f, 0.22f, 1f);
    private static readonly Color Green = new Color(0.27f, 0.80f, 0.38f, 1f);
    private static readonly Color Grey  = new Color(0.40f, 0.40f, 0.42f, 1f);
    private static readonly Color Red   = new Color(0.93f, 0.26f, 0.26f, 1f);
    private static readonly Color RowBg = new Color(1f, 1f, 1f, 0.07f);

    private const float KnobOffX = 17f;
    private const float KnobOnX = 51f;

    private class Row
    {
        public Image iconBg, offBar, track;
        public RectTransform knob;
        public TextMeshProUGUI label, status;
        public bool on;
        public Action<bool> onChanged;
    }

    private Sprite circle, rounded, speakerOn, speakerOff, note, slice, bar;
    private GameObject blocker;
    private RectTransform panelRT;
    private CanvasGroup panelGroup;
    private Image mainIcon;
    private Row musicRow, sliceRow;
    private Coroutine anim;
    private bool isOpen;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("SoundMenu: no Canvas found in the scene.");
            return;
        }

        BuildSprites();
        BuildUI(canvas.transform);

        AudioManager am = AudioManager.Instance;
        SetRow(musicRow, am != null ? am.MusicOn : true, false);
        SetRow(sliceRow, am != null ? am.SliceSoundOn : true, false);
        RefreshMainIcon();
    }

    private void Update()
    {
        if (musicRow == null) return;
        SlideKnob(musicRow);
        SlideKnob(sliceRow);
    }

    // =====================================================================
    //  UI
    // =====================================================================

    private void BuildUI(Transform canvas)
    {
        // Invisible full-screen blocker: click outside the panel to close it.
        Image blk = NewImage("SoundBlocker", canvas, null, new Color(0, 0, 0, 0), false);
        Stretch(blk.rectTransform, 0, 0, 0, 0);
        blk.raycastTarget = true;
        blk.gameObject.AddComponent<Button>().onClick.AddListener(Close);
        blocker = blk.gameObject;
        blocker.SetActive(false);

        // ----- Panel -----
        Image panelBorder = NewImage("SoundPanel", canvas, rounded, Gold, true);
        panelRT = panelBorder.rectTransform;
        Vector2 btnPos, panelPos;
        GetSoundButtonLayout(canvas, out btnPos, out panelPos);
        Place(panelRT, new Vector2(1, 1), new Vector2(1, 1), panelPos, new Vector2(380, 270));
        panelGroup = panelBorder.gameObject.AddComponent<CanvasGroup>();

        Image fill = NewImage("Fill", panelRT, rounded, Dark, true);
        Stretch(fill.rectTransform, 4, 4, 4, 4);

        TextMeshProUGUI title = NewLabel("Title", panelRT, "SOUND", 28, Gold, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 6;
        Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(340, 40));

        musicRow = CreateRow(panelRT, "MusicRow", "Music", note, -62, on =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusic(on);
        });
        sliceRow = CreateRow(panelRT, "SliceRow", "Slicing sounds", slice, -152, on =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetSliceSound(on);
        });

        panelRT.gameObject.SetActive(false);

        // ----- Main round button (drawn last so it stays on top) -----
        Image btnImg = NewImage("SoundButton", canvas, circle, Gold, false);
        btnImg.raycastTarget = true;
        RectTransform btnRT = btnImg.rectTransform;
        Place(btnRT, new Vector2(1, 1), new Vector2(1, 1), btnPos, new Vector2(84, 84));

        Image inner = NewImage("Inner", btnRT, circle, Dark, false);
        Stretch(inner.rectTransform, 4, 4, 4, 4);

        mainIcon = NewImage("Icon", btnRT, speakerOn, Color.white, false);
        Place(mainIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(50, 50));

        Button btn = btnImg.gameObject.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f);
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        btn.colors = cb;
        btn.onClick.AddListener(Toggle);
    }

    /// <summary>
    /// Places the sound button just to the left of the Pause button (same height),
    /// and the panel right below the sound button.
    /// </summary>
    private static void GetSoundButtonLayout(Transform canvas, out Vector2 btnPos, out Vector2 panelPos)
    {
        const float btnSize = 84f;
        const float gap = 20f;

        // Default = current Pause Button layout (top-right, 124x124, offset 40/40)
        Vector2 pausePos = new Vector2(-40f, -40f);
        Vector2 pauseSize = new Vector2(124f, 124f);

        foreach (RectTransform rt in canvas.GetComponentsInChildren<RectTransform>(true))
        {
            if (rt.name != "Pause Button") continue;
            if (rt.anchorMin == new Vector2(1, 1) && rt.anchorMax == new Vector2(1, 1))
            {
                pausePos = rt.anchoredPosition;
                pauseSize = rt.sizeDelta;
            }
            break;
        }

        float x = pausePos.x - pauseSize.x - gap;              // left of the pause button
        float y = pausePos.y - pauseSize.y * 0.5f + btnSize * 0.5f; // vertically centred on it
        btnPos = new Vector2(x, y);
        panelPos = new Vector2(x, y - btnSize - 12f);
    }

    private Row CreateRow(RectTransform parent, string name, string text, Sprite icon, float y, Action<bool> onChanged)
    {
        Row r = new Row { onChanged = onChanged };

        Image root = NewImage(name, parent, rounded, RowBg, true);
        root.raycastTarget = true;
        Place(root.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(344, 80));
        Button b = root.gameObject.AddComponent<Button>();
        b.targetGraphic = root;
        ColorBlock cb = b.colors;
        cb.highlightedColor = new Color(1.4f, 1.4f, 1.4f);
        cb.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        b.colors = cb;
        b.onClick.AddListener(() => SetRow(r, !r.on, true));

        // Icon in a coloured circle
        r.iconBg = NewImage("IconBg", root.rectTransform, circle, Grey, false);
        Place(r.iconBg.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(60, 60));
        Image ic = NewImage("Icon", r.iconBg.rectTransform, icon, Color.white, false);
        Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34, 34));
        r.offBar = NewImage("OffBar", r.iconBg.rectTransform, bar, Red, false);
        Place(r.offBar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44, 44));

        // Texts
        r.label = NewLabel("Label", root.rectTransform, text, 26, Color.white, TextAlignmentOptions.BottomLeft);
        r.label.fontStyle = FontStyles.Bold;
        r.label.rectTransform.anchorMin = new Vector2(0, 0.5f);
        r.label.rectTransform.anchorMax = new Vector2(1, 0.95f);
        r.label.rectTransform.offsetMin = new Vector2(84, 0);
        r.label.rectTransform.offsetMax = new Vector2(-96, 0);

        r.status = NewLabel("Status", root.rectTransform, "ON", 18, Green, TextAlignmentOptions.TopLeft);
        r.status.fontStyle = FontStyles.Bold;
        r.status.rectTransform.anchorMin = new Vector2(0, 0.05f);
        r.status.rectTransform.anchorMax = new Vector2(1, 0.5f);
        r.status.rectTransform.offsetMin = new Vector2(84, 0);
        r.status.rectTransform.offsetMax = new Vector2(-96, 0);

        // Switch
        r.track = NewImage("Track", root.rectTransform, rounded, Grey, true);
        Place(r.track.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(68, 34));
        Image knob = NewImage("Knob", r.track.rectTransform, circle, Color.white, false);
        r.knob = knob.rectTransform;
        Place(r.knob, new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(KnobOnX, 0), new Vector2(26, 26));

        return r;
    }

    // =====================================================================
    //  Behaviour
    // =====================================================================

    private void Toggle()
    {
        if (isOpen) Close(); else Open();
    }

    private void Open()
    {
        isOpen = true;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animate(true));
    }

    private void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animate(false));
    }

    private IEnumerator Animate(bool show)
    {
        blocker.SetActive(show);
        panelRT.gameObject.SetActive(true);
        panelGroup.interactable = show;
        panelGroup.blocksRaycasts = show;

        float duration = 0.18f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            float v = show ? EaseOutBack(k) : 1f - k;
            panelGroup.alpha = Mathf.Clamp01(v);
            panelRT.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, v);
            yield return null;
        }

        panelGroup.alpha = show ? 1f : 0f;
        panelRT.localScale = Vector3.one * (show ? 1f : 0.85f);
        if (!show) panelRT.gameObject.SetActive(false);
        anim = null;
    }

    private static float EaseOutBack(float k)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
    }

    private void SetRow(Row r, bool on, bool notify)
    {
        r.on = on;
        r.iconBg.color = on ? Green : Grey;
        r.offBar.enabled = !on;
        r.track.color = on ? Green : Grey;
        r.status.text = on ? "ON" : "OFF";
        r.status.color = on ? Green : new Color(0.7f, 0.7f, 0.7f);
        r.label.color = on ? Color.white : new Color(1f, 1f, 1f, 0.55f);

        if (!notify)
        {
            Vector2 p = r.knob.anchoredPosition;
            p.x = on ? KnobOnX : KnobOffX;
            r.knob.anchoredPosition = p;
        }
        else
        {
            r.onChanged?.Invoke(on);
            RefreshMainIcon();
        }
    }

    private void SlideKnob(Row r)
    {
        Vector2 p = r.knob.anchoredPosition;
        float target = r.on ? KnobOnX : KnobOffX;
        p.x = Mathf.MoveTowards(p.x, target, 400f * Time.unscaledDeltaTime);
        r.knob.anchoredPosition = p;
    }

    private void RefreshMainIcon()
    {
        bool anyOn = musicRow.on || sliceRow.on;
        mainIcon.sprite = anyOn ? speakerOn : speakerOff;
    }

    // =====================================================================
    //  Helpers
    // =====================================================================

    private static Image NewImage(string name, Transform parent, Sprite sprite, Color color, bool sliced)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.raycastTarget = false;
        return img;
    }

    private static TextMeshProUGUI NewLabel(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        t.enableWordWrapping = false;
        return t;
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void Stretch(RectTransform rt, float l, float b, float r, float t)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(l, b);
        rt.offsetMax = new Vector2(-r, -t);
    }

    // =====================================================================
    //  Procedural sprites (white shapes, tinted by Image.color)
    // =====================================================================

    private static readonly Vector2[] SpeakerPoly =
    {
        new Vector2(-52, -16), new Vector2(-30, -16), new Vector2(-2, -40),
        new Vector2(-2, 40), new Vector2(-30, 16), new Vector2(-52, 16)
    };

    private static readonly Vector2[] SpeakerMutedPoly =
    {
        new Vector2(-56, -16), new Vector2(-34, -16), new Vector2(-6, -40),
        new Vector2(-6, 40), new Vector2(-34, 16), new Vector2(-56, 16)
    };

    private static readonly Vector2[] NoteFlag =
    {
        new Vector2(8, 44), new Vector2(36, 26), new Vector2(38, 6), new Vector2(8, 24)
    };

    private void BuildSprites()
    {
        circle = MakeSprite(128, (x, y) => x * x + y * y <= 62f * 62f);

        rounded = MakeSprite(64, (x, y) =>
        {
            float qx = Mathf.Abs(x) - 10f;
            float qy = Mathf.Abs(y) - 10f;
            float d = new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0) - 22f;
            return d <= 0f;
        }, new Vector4(24, 24, 24, 24));

        speakerOn = MakeSprite(128, (x, y) =>
        {
            if (InPoly(x, y, SpeakerPoly)) return true;
            float dx = x + 2f;
            if (dx <= 0f) return false;
            float r = Mathf.Sqrt(dx * dx + y * y);
            float ang = Mathf.Abs(Mathf.Atan2(y, dx));
            if (ang > 0.75f) return false;
            return (r >= 20f && r <= 27f) || (r >= 36f && r <= 43f);
        });

        speakerOff = MakeSprite(128, (x, y) =>
        {
            if (InPoly(x, y, SpeakerMutedPoly)) return true;
            float u = x - 30f;
            if (Mathf.Abs(u) > 20f || Mathf.Abs(y) > 20f) return false;
            return Mathf.Abs(u - y) < 5.5f || Mathf.Abs(u + y) < 5.5f;
        });

        note = MakeSprite(128, (x, y) =>
        {
            float ex = (x + 14f) / 22f, ey = (y + 30f) / 16f;
            if (ex * ex + ey * ey <= 1f) return true;
            if (x >= 0f && x <= 8f && y >= -30f && y <= 44f) return true;
            return InPoly(x, y, NoteFlag);
        });

        slice = MakeSprite(128, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r >= 30f && r <= 38f) return true;
            return Mathf.Abs(x) < 56f && Mathf.Abs(x - y) < 7f;
        });

        bar = MakeSprite(128, (x, y) => Mathf.Abs(x) < 50f && Mathf.Abs(x + y) < 7f);
    }

    private static Sprite MakeSprite(int size, Func<float, float, bool> inside, Vector4? border = null)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        const int S = 3; // 3x3 supersampling for smooth edges
        float half = size / 2f;
        Color32[] px = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int hits = 0;
                for (int sy = 0; sy < S; sy++)
                    for (int sx = 0; sx < S; sx++)
                    {
                        float fx = x + (sx + 0.5f) / S - half;
                        float fy = y + (sy + 0.5f) / S - half;
                        if (inside(fx, fy)) hits++;
                    }
                px[y * size + x] = new Color32(255, 255, 255, (byte)(255 * hits / (S * S)));
            }
        }
        tex.SetPixels32(px);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, border ?? Vector4.zero);
    }

    private static bool InPoly(float x, float y, Vector2[] p)
    {
        bool c = false;
        for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
        {
            if (((p[i].y > y) != (p[j].y > y)) &&
                (x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x))
                c = !c;
        }
        return c;
    }
}
