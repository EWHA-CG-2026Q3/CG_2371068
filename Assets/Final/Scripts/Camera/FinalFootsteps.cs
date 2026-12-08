using System;
using UnityEngine;

namespace SilentPavilion.Final
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class FinalFootsteps : MonoBehaviour
    {
        public MidFirstPersonController walker;
        public Collider[] timber;
        public AudioClip[] dirtSteps, woodSteps;
        public AudioClip boardCreak;
        AudioSource source;
        int observedStep, played, woodenSteps;
        System.Random variation = new System.Random(721);
        public int WoodCount { get; private set; }
        public int DirtCount { get; private set; }

        void Awake()
        {
            source = GetComponent<AudioSource>();
            walker.footstepAudio = false;
            observedStep = walker.StepCount;
        }

        void LateUpdate() => PlayManualStep();

        public void PlayManualStep()
        {
            if (!walker.enabled || observedStep == walker.StepCount) return;
            observedStep = walker.StepCount;
            PlayAt(walker.transform.position, false);
        }

        public bool IsTimber(Vector3 feet)
        {
            Vector3 sample = feet + Vector3.up * .18f;
            return Physics.Raycast(sample, Vector3.down, out var hit, 1.15f, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) && hit.normal.y > .38f && Array.IndexOf(timber, hit.collider) >= 0;
        }

        public void PlayAt(Vector3 feet, bool guided)
        {
            bool wood = IsTimber(feet);
            var clips = wood ? woodSteps : dirtSteps;
            if (wood) ++WoodCount; else ++DirtCount;
            if (clips == null || clips.Length == 0) return;
            source.pitch = Mathf.Lerp(.92f, 1.08f, (float)variation.NextDouble());
            float volume = Mathf.Lerp(.88f, 1.11f, (float)variation.NextDouble()) * (guided ? .39f : .25f);
            source.PlayOneShot(clips[played++ % clips.Length], volume);
            if (wood && ++woodenSteps >= 5 && boardCreak != null && variation.NextDouble() < .67)
            {
                woodenSteps = 0;
                source.PlayOneShot(boardCreak, volume * .22f);
            }
        }
    }
}
