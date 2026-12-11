using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCounter
{
    internal sealed class BasementDust : MaskableGraphic
    {
        private const int Motes = 38;
        private const float Tau = 2f * Mathf.PI;
        private float time;

        private void Update()
        {
            time += Time.unscaledDeltaTime;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var area = rectTransform.rect;
            var vertex = UIVertex.simpleVert;
            for (int i = 0; i < Motes; i++)
            {
                float phase = Mathf.Repeat(i * .618034f, 1f);
                float flight = Mathf.Repeat(phase + time * (.010f + i % 4 * .003f), 1f);
                float x = Mathf.Repeat(i * .381966f, 1f) * .61f + .035f;
                x += Mathf.Sin(phase * Tau + time * .23f) * (.009f + i % 3 * .004f);
                float y = .20f + flight * .64f + Mathf.Cos(time * .35f + i) * .014f;
                float light = Mathf.Max(0f, 1f - Mathf.Abs(x - .42f) * 4f);
                float life = Mathf.Sin(flight * Mathf.PI);
                byte alpha = (byte)((27f + 84f * light) * life * life);
                float size = area.height * (.00065f + i % 5 * .00029f);
                float cx = area.xMin + x * area.width;
                float cy = area.yMin + y * area.height;
                vertex.color = new Color32(247, 215, 169, alpha);
                int first = mesh.currentVertCount;
                vertex.position = new Vector3(cx - size, cy, 0f);
                mesh.AddVert(vertex);
                vertex.position = new Vector3(cx, cy + size, 0f);
                mesh.AddVert(vertex);
                vertex.position = new Vector3(cx + size, cy, 0f);
                mesh.AddVert(vertex);
                vertex.position = new Vector3(cx, cy - size, 0f);
                mesh.AddVert(vertex);
                mesh.AddTriangle(first, first + 1, first + 2);
                mesh.AddTriangle(first + 2, first + 3, first);
            }
        }
    }
}
