using Chinese_Name.Naming.Game;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Chinese_Name.Heraldry;

// Do not modify avatars on unrelated screens (notably the GodTools actor board).
[HarmonyPatch(typeof(UiUnitAvatarElement), nameof(UiUnitAvatarElement.show))]
internal static class FamilyCrests
{
    private static int _frame;
    private static CrestCatalog _catalog;
    internal static void Clear() => _catalog = null;

    internal static void Postfix(UiUnitAvatarElement __instance, Actor pActor)
    {
        if (__instance.GetComponentInParent<UnitGenealogyElement>() == null &&
            __instance.GetComponentInParent<FamilyMembersContainer>() == null) return;
        const string id = "ChineseName.Branch";
        var node = __instance.transform.Find(id);
        var surname = pActor?.data != null ? VanillaNames.SurnameOf(pActor) : null;
        if (string.IsNullOrWhiteSpace(surname))
        {
            if (node != null) node.gameObject.SetActive(false);
            return;
        }
        if (node == null)
        {
            var badge = new GameObject(id, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            badge.raycastTarget = false;
            var rect = badge.rectTransform;
            rect.SetParent(__instance.transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(11, 11);
            rect.anchoredPosition = new Vector2(2, -2);
            node = rect;
        }
        node.gameObject.SetActive(true);
        if (_frame != Time.frameCount || _catalog == null)
        {
            _frame = Time.frameCount;
            _catalog = new CrestCatalog();
        }
        HeraldryService.BindWorld(node.GetComponent<Image>(), surname, _catalog.Profile(_catalog.Resolve(pActor)));
    }
}
