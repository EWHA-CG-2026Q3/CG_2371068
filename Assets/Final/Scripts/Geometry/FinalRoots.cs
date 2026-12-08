using UnityEngine;

namespace SilentPavilion.Final
{
    public static class FinalRoots
    {
        public static Mesh Build()
        {
            const int length = 48, around = 16;
            int stride = around + 1;
            Vector3[] vertices = new Vector3[(length + 1) * stride];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] indices = new int[length * around * 6];
            for (int i = 0; i <= length; ++i)
            {
                float t = i / (float)length;
                float turn = t * 7.7f + .36f * Mathf.Sin(3 * Mathf.PI * t);
                float rise = Mathf.SmoothStep(0, 1, t);
                float radius = Mathf.Lerp(.52f, .24f, rise);
                for (int j = 0; j <= around; ++j)
                {
                    float a = j * 2 * Mathf.PI / around;
                    float taper = Mathf.Lerp(.18f, .023f, t);
                    float rib = 1 + .23f * Mathf.Cos(a * 5 + turn * 1.8f);
                    float r = radius + taper * rib * Mathf.Cos(a);
                    vertices[i * stride + j] = new Vector3(r * Mathf.Cos(turn),
                        .08f + 1.28f * rise + taper * rib * Mathf.Sin(a),
                        .76f * r * Mathf.Sin(turn));
                    uv[i * stride + j] = new Vector2(j / (float)around, 3 * t);
                }
            }
            int k = 0;
            for (int i = 0; i < length; ++i)
            for (int j = 0; j < around; ++j)
            {
                int a = i * stride + j, b = a + stride;
                indices[k++] = a; indices[k++] = a + 1; indices[k++] = b;
                indices[k++] = a + 1; indices[k++] = b + 1; indices[k++] = b;
            }
            var mesh = new Mesh { name = "Ribbed climbing root", vertices = vertices, uv = uv, triangles = indices };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            return mesh;
        }
    }
}
