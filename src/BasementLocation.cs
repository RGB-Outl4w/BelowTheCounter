using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCounter
{
    internal sealed class BasementLocation
    {
        private readonly Action closeControls;
        // X and Y mark the soil in the source illustration. Z is the sprite width in source pixels.
        private static readonly Vector3[] StarterBeds = { new(651, 605, 208), new(958, 528, 144) };
        private static readonly Vector3[] ExpandedBeds =
        {
            new(613, 611, 202), new(886, 530, 139), new(984, 504, 107), new(1057, 487, 89),
            new(786, 610, 190), new(1001, 530, 128)
        };
        private static readonly int[] StarterDepthOrder = { 1, 0 };
        private static readonly int[] ExpandedDepthOrder = { 3, 2, 1, 5, 4, 0 };
        private readonly Image[] plants = new Image[6];
        private RectTransform canvas;
        private Image backdrop;
        private Image artwork;
        private Image veil;
        private string scene;
        private Coroutine transition;
        private bool closing;
        private bool leaveRequested;

        public BasementLocation(Action closeControls) => this.closeControls = closeControls;

        public void Enter(int level, Action openControls)
        {
            var ui = CustomUIManager.Instance;
            if (ui == null || !CustomUIManager.HasLayer(CustomUIManager.LAYER_PAPER)
                || backdrop != null || transition != null || ModHelper.IsOutsideStore())
                return;
            if (StoreUIManager.Instance == null || StoreUIManager.Instance.blackscreen.gameObject.activeSelf)
                return;

            canvas = ui.GetLayerRoot(CustomUIManager.LAYER_PAPER);
            ui.HideTooltip(null);
            Fade(() =>
            {
                backdrop = FullSurface("Below the Counter · Cellar", canvas, Color.black);
                backdrop.gameObject.AddComponent<StoreUI>();
                artwork = FullSurface("Cellar artwork", backdrop.rectTransform, Color.white);
                artwork.raycastTarget = false;
                var aspect = artwork.gameObject.AddComponent<AspectRatioFitter>();
                aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                aspect.aspectRatio = 16f / 9f;
                ShowLevel(level);
                var dust = new GameObject("Cellar dust", typeof(RectTransform), typeof(BasementDust));
                var dustRect = (RectTransform)dust.transform;
                dustRect.SetParent(artwork.rectTransform, false);
                Frame(dustRect, Vector2.zero, Vector2.one);
                dust.GetComponent<BasementDust>().raycastTarget = false;
                AddStairExit();
                openControls();
            }, 0.30f);
        }

        public void Refresh(int level, Action update)
        {
            if (scene == SceneForLevel(level))
            {
                update();
                return;
            }
            CustomUIManager.Instance?.HideTooltip(null);
            Fade(() =>
            {
                ShowLevel(level);
                update();
            }, 0.26f);
        }

        private static string SceneForLevel(int level) =>
            level == 0 ? "scene_sealed" : level == 1 ? "scene_growroom" : "scene_expanded";

        private void ShowLevel(int level)
        {
            if (artwork == null)
                return;
            scene = SceneForLevel(level);
            artwork.sprite = CustomUIManager.Instance.GetModSprite(ModEntry.Id, scene);
            artwork.enabled = artwork.sprite != null;
        }

        public void ShowPlants(BasementState state, Catalog catalog)
        {
            if (artwork == null || state == null || state.Level == 0)
                return;

            var positions = state.Level == 1 ? StarterBeds : ExpandedBeds;
            for (int i = 0; i < state.Plots.Length && i < positions.Length; i++)
            {
                if (plants[i] == null)
                {
                    plants[i] = FullSurface("Bed foliage " + (i + 1), artwork.rectTransform, Color.white);
                    plants[i].raycastTarget = false;
                }
                var plot = state.Plots[i];
                var crop = catalog.FindCrop(plot.Seed);
                var plant = plants[i];
                int stage = plot.Pending > 0 ? 3 : plot.Growth == 0 ? 1 : 2;
                plant.sprite = crop == null ? null : CustomUIManager.Instance.GetModSprite(ModEntry.Id, $"plant_{crop.Key}_{stage}");
                plant.enabled = plant.sprite != null;
                var p = positions[i];
                // The foliage texture roots at 88% of its height from the top.
                float left = p.x - p.z * .5f;
                float top = p.y - p.z * .88f;
                FrameInArtwork(plant.rectTransform, left, top, left + p.z, top + p.z);
                Color32 light = i == 0 || i == 4 ? new Color32(237, 216, 174, 255) : new Color32(197, 185, 157, 255);
                plant.color = light;
            }
            // Draw the farthest occupied beds first, then the dust and hatch over the room.
            int depth = 0;
            foreach (int i in state.Level == 1 ? StarterDepthOrder : ExpandedDepthOrder)
                if (plants[i] != null)
                    plants[i].transform.SetSiblingIndex(depth++);
        }

        private void AddStairExit()
        {
            var door = FullSurface("Stairs to shop", artwork.rectTransform, Color.white);
            FrameInArtwork(door.rectTransform, 103, 44, 283, 294);
            door.sprite = CustomUIManager.Instance.GetModSprite(ModEntry.Id, "door_highlight");
            var button = door.gameObject.AddComponent<Button>();
            button.targetGraphic = door;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var color = ColorBlock.defaultColorBlock;
            color.normalColor = Color.clear;
            color.highlightedColor = Color.white;
            color.pressedColor = new Color32(219, 171, 106, 255);
            button.colors = color;
            door.canvasRenderer.SetAlpha(0f);
            button.onClick.AddListener(Leave);
            CustomUIElement.Bind(door.gameObject, "stairs").SetTooltip(BasementWindow.T("tip_return"));
        }

        public void Leave()
        {
            if (closing || backdrop == null)
                return;
            if (transition != null)
            {
                leaveRequested = true;
                return;
            }
            if (canvas == null || !canvas.gameObject.activeInHierarchy)
            {
                Reset();
                return;
            }

            closing = true;
            CustomUIManager.Instance?.HideTooltip(null);
            Fade(ClearRoom, 0.23f);
        }

        public void Reset()
        {
            leaveRequested = false;
            closing = true;
            if (transition != null)
                ModHelper.StopCoroutine(ModEntry.Id, transition);
            FinishFade();
            ClearRoom();
        }

        private void Fade(Action swap, float duration)
        {
            veil = FullSurface("Basement fade", canvas, Color.clear);
            veil.gameObject.AddComponent<StoreUI>();
            transition = ModHelper.StartCoroutine(ModEntry.Id, FadeThroughBlack(swap, duration));
            if (transition == null)
                Reset();
        }

        private IEnumerator FadeThroughBlack(Action swap, float seconds)
        {
            try
            {
                for (float elapsed = 0f; veil != null && elapsed < seconds; elapsed += Time.unscaledDeltaTime)
                {
                    veil.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, elapsed / seconds));
                    yield return null;
                }
                if (veil == null || canvas == null)
                    yield break;

                veil.color = Color.black;
                bool swapped = false;
                try
                {
                    swap();
                    swapped = true;
                }
                finally
                {
                    if (!swapped)
                        ClearRoom();
                }
                veil.transform.SetAsLastSibling();
                yield return new WaitForSecondsRealtime(0.10f);
                for (float elapsed = 0f; veil != null && elapsed < seconds; elapsed += Time.unscaledDeltaTime)
                {
                    veil.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(1f, 0f, elapsed / seconds));
                    yield return null;
                }
            }
            finally
            {
                FinishFade();
            }
            if (leaveRequested)
            {
                leaveRequested = false;
                Leave();
            }
        }

        private void FinishFade()
        {
            if (veil != null)
                UnityEngine.Object.Destroy(veil.gameObject);
            veil = null;
            transition = null;
            closing = false;
        }

        private void ClearRoom()
        {
            closeControls();
            if (backdrop != null)
                UnityEngine.Object.Destroy(backdrop.gameObject);
            backdrop = artwork = null;
            scene = null;
            Array.Clear(plants, 0, plants.Length);
        }

        private static Image FullSurface(string name, RectTransform parent, Color color)
        {
            var surface = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)surface.transform;
            rect.SetParent(parent, false);
            Frame(rect, Vector2.zero, Vector2.one);
            var image = surface.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static void Frame(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void FrameInArtwork(RectTransform rect, float left, float top, float right, float bottom)
        {
            Frame(rect, new Vector2(left / 1672f, 1f - bottom / 941f),
                new Vector2(right / 1672f, 1f - top / 941f));
        }
    }

    // The game's Escape resolver hides its topmost paper panel directly.
    internal sealed class BasementControlsVisibility : MonoBehaviour
    {
        public Action Hidden;

        private void OnDisable() => Hidden?.Invoke();
    }
}
