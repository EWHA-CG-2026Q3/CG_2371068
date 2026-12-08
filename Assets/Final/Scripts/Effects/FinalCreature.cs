using UnityEngine;

namespace SilentPavilion.Final
{
    public sealed class FinalCreature : MonoBehaviour
    {
        public Transform playerView;
        public MeshFilter upperBody;
        public MeshFilter eyes;
        public Transform mouth;
        public AudioSource jawSound, screenSound;
        public AudioClip creak, snap, staticBurst;
        public float responseDistance = 3.2f;
        public float OpenAmount { get; private set; }

        static readonly Vector3 Neck = new(0, 1.83f, -.235f);
        static readonly Vector3 Pelvis = new(0, .88f, .04f);
        Mesh bodySource, eyeSource, bodyMesh, eyeMesh;
        Vector3[] rest, animated, eyeRest, eyeAnimated;
        Quaternion gaze = Quaternion.identity;
        float untilBurst;
        float burstStart = -100;
        FinalJaw jaw;
        bool creaked, snapped;
        uint random = 137;
        static readonly int Glitch = Shader.PropertyToID("_PavilionGlitch");

        void OnEnable()
        {
            bodySource = upperBody.sharedMesh;
            eyeSource = eyes.sharedMesh;
            bodyMesh = Instantiate(bodySource);
            eyeMesh = Instantiate(eyeSource);
            bodyMesh.MarkDynamic();
            bodySourceNormals = bodySource.normals;
            rest = bodySource.vertices;
            animated = new Vector3[rest.Length];
            eyeRest = eyeSource.vertices;
            eyeAnimated = new Vector3[eyeRest.Length];
            upperBody.sharedMesh = bodyMesh;
            eyes.sharedMesh = eyeMesh;
            jaw = mouth.GetComponent<FinalJaw>();
        }

        void LateUpdate()
        {
            Simulate(Time.time, Time.deltaTime);
        }

        public void Simulate(float time, float dt)
        {
            Vector3 local = transform.InverseTransformPoint(playerView.position);
            Vector3 direction = local - Neck;
            float distance = Vector2.Distance(new Vector2(local.x, local.z), Vector2.zero);
            float close = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.77f, responseDistance, distance));
            float focus = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.8f, 4.5f, distance));
            OpenAmount = Mathf.MoveTowards(OpenAmount, close, dt * (close > OpenAmount ? .43f : .72f));

            float yaw = Mathf.Clamp(Mathf.Atan2(-direction.x, -direction.z) * Mathf.Rad2Deg, -67, 67);
            float pitch = Mathf.Clamp(Mathf.Atan2(direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg, -21, 18);
            gaze = Quaternion.Slerp(gaze, Quaternion.Euler(pitch * focus, yaw * focus, 0), 1 - Mathf.Exp(-dt * 1.8f));

            float wave = Mathf.Sin(time * (2 * Mathf.PI * .22f));
            Matrix4x4 breath = Matrix4x4.TRS(Pelvis + Vector3.up * (.012f * wave),
                Quaternion.Euler(3.2f * wave, 0, .9f * Mathf.Sin(time * .8f)),
                new Vector3(1 + .028f * wave, 1 + .007f * wave, 1 + .028f * wave))
                * Matrix4x4.Translate(-Pelvis);
            Matrix4x4 head = Matrix4x4.TRS(Neck, gaze, Vector3.one) * Matrix4x4.Translate(-Neck);
            float open = Mathf.SmoothStep(0, 1, OpenAmount);
            for (int i = 0; i < rest.Length; ++i)
            {
                Vector3 p = rest[i];
                float headWeight = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.72f, 2.03f, p.y));
                float cheek = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.065f, .15f, Mathf.Abs(p.x)))
                    * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.175f, .28f, Mathf.Abs(p.x))))
                    * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.87f, 1.99f, p.y))
                    * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.02f, 2.15f, p.y)));
                float ridge = Mathf.Sin(p.x * 151 + 2 * Mathf.Sin(p.y * 36)) * Mathf.Sin(p.z * 61 + p.y * 9);
                p += Vector3.Scale(bodySourceNormals[i], new Vector3(.006f, .008f, .009f)) * ridge;
                p.x += Mathf.Sign(p.x) * .027f * cheek * open;
                p.y -= .095f * cheek * open;
                p.z -= .018f * cheek * open;
                animated[i] = breath.MultiplyPoint3x4(Vector3.Lerp(p, head.MultiplyPoint3x4(p), headWeight));
            }
            bodyMesh.vertices = animated;
            bodyMesh.RecalculateNormals();
            bodyMesh.RecalculateTangents();
            bodyMesh.RecalculateBounds();
            for (int i = 0; i < eyeRest.Length; ++i)
                eyeAnimated[i] = (breath * head).MultiplyPoint3x4(eyeRest[i] + new Vector3(0,.082f,-.056f));
            eyeMesh.vertices = eyeAnimated;
            eyeMesh.RecalculateBounds();

            mouth.localPosition = (breath * head).MultiplyPoint3x4(new Vector3(.007f, 2.073f, -.325f));
            mouth.localRotation = breath.rotation * gaze;
            jaw.Apply(open);
            if (OpenAmount > .15f && !creaked)
            {
                creaked = true;
                if (jawSound != null && creak != null) jawSound.PlayOneShot(creak, .52f);
            }
            if (OpenAmount > .64f && !snapped)
            {
                snapped = true;
                if (jawSound != null && snap != null) jawSound.PlayOneShot(snap, .46f);
            }
            if (OpenAmount < .055f) creaked = snapped = false;

            if (focus > .14f && time >= untilBurst)
            {
                random = unchecked(random * 1664525u + 1013904223u);
                untilBurst = time + Mathf.Lerp(4.7f, 2.1f, focus) + (random & 1023) / 1023f * 1.45f;
                burstStart = time;
                if (focus > .34f && screenSound != null && staticBurst != null)
                    screenSound.PlayOneShot(staticBurst, .10f + .14f * focus);
            }
            float age = (time - burstStart) / .23f;
            float pulse = age >= 0 && age < 1 ? Mathf.Sin(age * Mathf.PI) : 0;
            Shader.SetGlobalVector(Glitch, new Vector4(.12f * focus + .22f * open, pulse * focus, time, open));
        }

        Vector3[] bodySourceNormals;

        void OnDisable()
        {
            Shader.SetGlobalVector(Glitch, Vector4.zero);
            if (upperBody != null) upperBody.sharedMesh = bodySource;
            if (eyes != null) eyes.sharedMesh = eyeSource;
            if (bodyMesh != null) Destroy(bodyMesh);
            if (eyeMesh != null) Destroy(eyeMesh);
        }
    }
}
