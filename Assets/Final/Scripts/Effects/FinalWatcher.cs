using UnityEngine;

namespace SilentPavilion.Final
{
    public sealed class FinalWatcher : MonoBehaviour
    {
        public Transform viewer, eyePair;
        public Vector3 coverPosition;
        public float phase;
        public float hideAt = 3.2f;
        public float visibleUntil = 18f;
        static readonly int Visibility = Shader.PropertyToID("_EyeVisibility");
        Vector3 peek;
        float visibility = 1;
        MeshRenderer[] eyes;
        MaterialPropertyBlock properties;

        public float VisibleAmount { get; private set; }

        void Awake()
        {
            peek = transform.position;
            eyes = eyePair.GetComponentsInChildren<MeshRenderer>();
            properties = new MaterialPropertyBlock();
        }

        void LateUpdate() => UpdateEyes(Time.time, Time.deltaTime);

        public void UpdateEyes(float time, float dt)
        {
            Vector3 direction = viewer.position - peek;
            float distance = direction.magnitude;
            float safe = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(hideAt, hideAt + 1.1f, distance));
            visibility = Mathf.MoveTowards(visibility, safe, dt * (safe < visibility ? 1.55f : .55f));
            transform.position = Vector3.Lerp(coverPosition, peek, Mathf.SmoothStep(0, 1, visibility));
            if (direction.sqrMagnitude > .01f)
                eyePair.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            float t = time + phase;
            float period = 4.1f + 1.3f * Mathf.Sin(Mathf.Floor(t / 8.4f) * 3.17f + phase);
            float aperture = Mathf.InverseLerp(.025f, .12f, Mathf.Abs(Mathf.Repeat(t, period) - .19f));
            float blink = Mathf.SmoothStep(0, 1, aperture);
            float fog = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(8, visibleUntil, distance));
            VisibleAmount = visibility * fog * Mathf.Lerp(.04f, 1, blink);
            eyePair.localScale = new Vector3(1, Mathf.Lerp(.12f, 1, blink), 1);
            properties.SetFloat(Visibility, VisibleAmount);
            foreach (MeshRenderer eye in eyes) eye.SetPropertyBlock(properties);
        }
    }
}

