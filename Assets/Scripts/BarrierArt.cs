using UnityEngine;

/// <summary>
/// Checkpoint look (Drive: حاجز): "عوائق الحاجز" then "حاجز" next to each other, the same
/// whether the road is open or closed. Pictures at their own size (Resources/Barrier).
/// </summary>
public static class BarrierArt
{
    public static void Apply(GameObject root)
    {
        var booth = Resources.Load<Sprite>("Barrier/حاجز");
        var obstacles = Resources.Load<Sprite>("Barrier/عوائق الحاجز");
        var sr = root.GetComponent<SpriteRenderer>();
        if (booth == null || obstacles == null || sr == null)
        {
            Debug.LogWarning("BarrierArt: missing Resources/Barrier pictures");
            return;
        }

        // No scaling on the art: move the old scale into the colliders instead.
        Vector3 scale = root.transform.localScale;
        if (scale != Vector3.one)
        {
            foreach (var box in root.GetComponents<BoxCollider2D>())
            {
                box.size = Vector2.Scale(box.size, scale);
                box.offset = Vector2.Scale(box.offset, scale);
            }
            root.transform.localScale = Vector3.one;
        }

        // The old placeholder shapes on children (e.g. the solid block) are hidden.
        foreach (var child in root.GetComponentsInChildren<SpriteRenderer>(true))
            if (child != sr) child.enabled = false;

        sr.sprite = booth;
        sr.color = Color.white;
        sr.sortingOrder = -1;

        // Obstacles first (left), then the checkpoint, bottoms on the same line.
        float boothLeft = booth.bounds.min.x;
        float bottom = booth.bounds.min.y;
        var go = new GameObject("عوائق الحاجز");
        go.transform.SetParent(root.transform, false);
        go.transform.localPosition = new Vector3(boothLeft - obstacles.bounds.extents.x, bottom, 0f);
        var osr = go.AddComponent<SpriteRenderer>();
        osr.sprite = obstacles;
        osr.sortingOrder = -1;
    }
}
