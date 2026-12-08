using UnityEngine;
using UnityEngine.InputSystem;

namespace SilentPavilion.Final
{
    public sealed class FinalTour : MonoBehaviour
    {
        const int SamplesPerLeg = 40;
        public MidFirstPersonController walker;
        public Camera view;
        public Vector3[] route;
        public Vector3[] lookAt;
        public float[] pauseAt;
        public AudioClip[] footsteps;
        [Min(.15f)] public float walkSpeed = .86f;
        [Min(5)] public float turnSpeed = 43;
        float[] distances;
        int leg, nextFoot;
        float distance, speed, hold, gaitDistance, gaitWeight, initialEase;
        float poseParameter;
        bool running;
        Vector3 startPosition, startViewOffset;
        Quaternion startRotation, startViewRotation, heading;
        CharacterController motor;
        AudioSource sound;

        public bool Running => running;
        public float PathLength => distances[distances.Length - 1];
        public float Travelled => distance;
        public float Speed => speed;
        public int StepCount => nextFoot;

        void Awake()
        {
            motor = walker.GetComponent<CharacterController>();
            sound = GetComponent<AudioSource>();
            distances = new float[(route.Length - 1) * SamplesPerLeg + 1];
            Vector3 previous = route[0];
            for (int i = 1; i < distances.Length; ++i)
            {
                Vector3 p = Curve(route, i / (float)SamplesPerLeg);
                distances[i] = distances[i - 1] + Vector3.Distance(previous, p);
                previous = p;
            }
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
                SetRunning(!running);
            if (running) Advance(Mathf.Min(Time.deltaTime, .05f));
        }

        public void SetRunning(bool value)
        {
            if (value == running) return;
            running = value;
            if (value)
            {
                startPosition = walker.transform.position;
                startRotation = walker.transform.rotation;
                startViewOffset = view.transform.localPosition;
                startViewRotation = view.transform.localRotation;
                heading = view.transform.rotation;
                walker.enabled = false;
                motor.enabled = false;
                leg = nextFoot = 0;
                distance = speed = gaitDistance = gaitWeight = poseParameter = 0;
                initialEase = .55f;
                hold = StopTime(0);
            }
            else
            {
                walker.transform.SetPositionAndRotation(startPosition, startRotation);
                view.transform.SetLocalPositionAndRotation(startViewOffset, startViewRotation);
                motor.enabled = true;
                walker.enabled = true;
            }
        }

        static Vector3 Curve(Vector3[] points, float parameter)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(parameter), 0, points.Length - 2);
            return MidMeshBuilder.CatmullRom(points[Mathf.Max(0, i - 1)], points[i], points[i + 1],
                points[Mathf.Min(points.Length - 1, i + 2)], Mathf.Clamp01(parameter - i));
        }

        float StopTime(int node) => pauseAt != null && node < pauseAt.Length ? pauseAt[node] : 0;

        public Vector3 PositionAt(float metres, out float parameter)
        {
            metres = Mathf.Clamp(metres, 0, PathLength);
            int i = System.Array.BinarySearch(distances, metres);
            if (i < 0) i = ~i;
            int hi = Mathf.Clamp(i, 1, distances.Length - 1);
            int lo = hi - 1;
            parameter = (lo + Mathf.InverseLerp(distances[lo], distances[hi], metres)) / SamplesPerLeg;
            return Curve(route, parameter);
        }

        public void Advance(float dt)
        {
            if (!running || dt <= 0) return;
            float previousDistance = distance;
            bool finished = leg >= route.Length - 1;
            if (initialEase > 0)
                initialEase = Mathf.MoveTowards(initialEase, 0, dt);
            else if (hold > 0)
                hold = Mathf.MoveTowards(hold, 0, dt);
            else if (finished)
            {
                SetRunning(false);
                return;
            }
            else
            {
                float end = distances[(leg + 1) * SamplesPerLeg];
                float remaining = Mathf.Max(0, end - distance);
                bool stopping = StopTime(leg + 1) > 0 || leg == route.Length - 2;
                float desired = stopping ? Mathf.Min(walkSpeed, Mathf.Sqrt(2 * .64f * remaining)) : walkSpeed;
                speed = Mathf.MoveTowards(speed, desired, dt * .67f);
                if (remaining <= Mathf.Max(.002f, speed * dt))
                {
                    distance = end;
                    ++leg;
                    hold = StopTime(leg);
                    if (stopping) speed = 0;
                }
                else distance += speed * dt;
            }

            Vector3 position = PositionAt(distance, out poseParameter);
            if (initialEase > 0)
            {
                Vector3 previous = walker.transform.TransformPoint(startViewOffset);
                position = Vector3.Lerp(previous, position, 1 - Mathf.Exp(-dt * 4.5f));
            }
            Vector3 target = Curve(lookAt, poseParameter);
            Vector3 direction = target - position;
            if (direction.sqrMagnitude > .014f)
            {
                float pitch = Mathf.Clamp(Mathf.Atan2(direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg, -22, 18);
                float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                var desired = Quaternion.Euler(-pitch, yaw, 0);
                var damped = Quaternion.Slerp(heading, desired, 1 - Mathf.Exp(-dt * 2.7f));
                heading = Quaternion.RotateTowards(heading, damped, turnSpeed * dt);
            }

            float moved = distance - previousDistance;
            gaitDistance += moved;
            gaitWeight = Mathf.MoveTowards(gaitWeight, Mathf.Clamp01(speed / walkSpeed), dt * 3.2f);
            const float step = .69f;
            float phase = gaitDistance / step * Mathf.PI;
            int foot = Mathf.FloorToInt(gaitDistance / step);
            if (foot > nextFoot)
            {
                nextFoot = foot;
                if (sound != null && footsteps != null && footsteps.Length > 0)
                {
                    var clip = footsteps[foot % footsteps.Length];
                    if (clip != null) sound.PlayOneShot(clip, .39f);
                }
            }
            Vector3 bob = heading * Vector3.right * (.009f * Mathf.Sin(phase))
                - Vector3.up * (.013f * (1 - Mathf.Cos(phase * 2)) * .5f);
            walker.transform.position = position - Vector3.up * 1.64f;
            view.transform.SetPositionAndRotation(position + bob * gaitWeight, heading);
        }
    }
}

