using System;
using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;
using UnityEngine;
using UnityEngine.UI;
using static Chinese_Name.Naming.Game.NativeNamingSettings;

namespace Chinese_Name.Heraldry;

/// <summary>Preview changes locally. Only an explicit confirmation writes a variant to this world.</summary>
internal sealed class CrestPanel : MonoBehaviour
{
    private static CrestPanel _open;
    private const string Back = "ui/special/windowInnerSlicedRoundWhite";
    private static readonly Color Gold = new Color32(241, 209, 134, 255);

    internal static void Open(NamingStatistics.Surname line, HeraldryProfile profile)
    {
        var window = ScrollWindow.getCurrentWindow();
        if (window == null || line == null) return;
        if (_open != null) Destroy(_open.gameObject);
        var parent = window.transform.Find("Background") ?? window.transform;
        var panel = Box(parent, "ChineseName.Crest", 0, 0, 248, 210, new Color32(30, 33, 30, 255));
        _open = panel.gameObject.AddComponent<CrestPanel>();
        Box(panel, "Border", 0, 0, 244, 206, new Color32(107, 105, 74, 255));
        Box(panel, "Paper", 0, 0, 240, 202, new Color32(51, 61, 52, 255));
        var tile = Box(panel, "Tile", -71, 37, 78, 78, Color.clear);
        var image = Box(tile, "Emblem", 0, 0, 66, 66, Color.white).GetComponent<Image>();
        image.type = Image.Type.Simple;
        image.raycastTarget = false;
        string surname = line.Name;
        int variant = CrestCatalog.Variant(surname);
        TextAt(panel, "Title", 0, 86, 222, 14, Gold, surname + "  ·  " + line.Area.Name);
        string locality = line.LargestKingdom?.Name ?? "—";
        TextAt(panel, "People", 42, 64, 133, 12, Gold,
            line.People + " 人   " + (100d * line.People / line.Area.Surnamed).ToString("0.##") + "%");
        TextAt(panel, "Spread", 42, 45, 133, 10, Color.white,
            line.Kingdoms.Count + " 国   " + line.Cultures.Count + " 文化   " + line.Clans.Count + " 氏族");
        TextAt(panel, "Home", 42, 26, 133, 10, Color.white, "主要分布国  " + locality);
        TextAt(panel, "Leaders", 42, 8, 133, 10, Color.white,
            "国王 " + line.Kings + "     城主 " + line.Leaders);
        TextAt(panel, "Notice", 0, -48, 220, 10, Gold, "确认后将更改当前世界全部同姓者的印章");
        void Close() => Destroy(panel.gameObject);
        CrestDesign Shown() => CrestDesign.Create(surname, profile, variant);
        void UpdatePreview()
        {
            bool pictorial = Inscription.Face(variant) == CrestFace.Pictorial;
            panel.Find("Mode/Label").GetComponent<Text>().text = pictorial ? "用文字" : "用图案";
            panel.Find("Motif/Label").GetComponent<Text>().text = pictorial ? "换图案" : "换印式";
            HeraldryService.Bind(image, surname, profile, variant);
        }
        Add("Next", "换一枚", -90, -22, 42, () =>
        {
            variant = Inscription.SetFace((variant & 65535) % 65535 + 1, Inscription.Face(variant));
            UpdatePreview();
        });
        Add("Motif", "换印式", -45, -22, 42, () =>
        {
            var face = Inscription.Face(variant);
            variant = face == CrestFace.Pictorial ? CrestDesign.NextMotif(variant, Shown()) :
                Inscription.SetFace(variant, (CrestFace)(((int)face + 1) % 3));
            UpdatePreview();
        });
        Add("Color", "换印泥", 0, -22, 42, () => { variant = CrestDesign.NextColor(variant, Shown()); UpdatePreview(); });
        Add("Mode", "用图案", 45, -22, 42, () =>
        {
            variant = Inscription.SetFace(variant,
                Inscription.Face(variant) == CrestFace.Pictorial ? CrestFace.Letter : CrestFace.Pictorial);
            UpdatePreview();
        });
        Add("Default", "还原", 90, -22, 42, () => { variant = 0; UpdatePreview(); });
        UpdatePreview();
        Add("Cancel", "取消", -56, -76, 108, Close);
        Add("Apply", "确认", 56, -76, 108, () => { HeraldryService.SetVariant(surname, variant); Close(); });

        void Add(string id, string caption, int x, int y, int width, Action action)
        {
            var button = Box(panel, id, x, y, width, 22, id == "Apply" ? new Color32(78, 116, 62, 255) :
                new Color32(81, 88, 65, 255)).gameObject.AddComponent<Button>();
            button.targetGraphic = button.GetComponent<Image>();
            button.onClick.AddListener(() => action());
            TextAt(button.transform, "Label", 0, 0, width - 2, 11, Color.white, caption);
        }
    }

    private void OnDisable()
    {
        if (_open == this) _open = null;
        Destroy(gameObject);
    }

    private static RectTransform Box(Transform parent, string name, float x, float y,
        float width, float height, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
        image.sprite = SpriteTextureLoader.getSprite(Back);
        image.type = Image.Type.Sliced;
        image.color = color;
        return rect;
    }

    private static void TextAt(Transform parent, string id, int x, int y, int width, int size, Color color, string value)
    {
        var text = new GameObject(id, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        text.rectTransform.SetParent(parent, false);
        text.rectTransform.sizeDelta = new Vector2(width, 20);
        text.rectTransform.anchoredPosition = new Vector2(x, y);
        text.font = EditorFont();
        text.alignment = TextAnchor.MiddleCenter;
        text.supportRichText = false;
        text.raycastTarget = false;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 7;
        text.resizeTextMaxSize = size;
        text.fontSize = size;
        text.color = color;
        text.text = value;
    }
}
