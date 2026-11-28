using System;
using System.Collections.Generic;
using HunterAllen.AudioTools;
using HunterAllen.Utility;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public class CharacterEars : ICharacterBrainUser
    {
        public CharacterBrain Brain { get; set; }
        public SoundListener Ears;
        [SerializeField]
        List<string> _tags = new() { "Default" };

        public float VolumeThreshold = 0.05f;
        [SerializeField]
        float _certaintyLossRate = 0.334f;

        List<string> _inactiveEmitters = new();

        public void _Initialize(CharacterBrain brain)
        {
            Ears.OnHearSound += OnHearSound;
            Ears.OnStopHearingSound += OnStopHearingSound;
        }
        public void Update()
        {
            foreach (var sound in Ears.ActiveEmissions)
            {
                if (!Brain.Points.TryGetValue(sound.EmitterId, out var point)) continue;

                var position = sound.Position();
                var certainty = point.Item2;
                if (point.Item1 != position)
                {
                    Brain.Points[sound.EmitterId] = (position, certainty);
                }
                // if (certainty != sound.Volume)
                // {
                //     Brain.Points[sound.EmitterId] = (point.Item1, sound.Volume);
                // }

                Brain.Points[sound.EmitterId] = (point.Item1, Mathf.Min(1f, certainty + sound.Volume * Time.deltaTime));
            }
            for (int i = _inactiveEmitters.Count - 1; i >= 0; i--)
            {
                // TO DO - Redo certainty handling
                
                // var id = _inactiveEmitters[i];
                
                // if (Brain.Points.TryGetValue(id, out var point))
                // {
                //     var newPoint = (point.Item1, point.Item2 - (_certaintyLossRate * Time.deltaTime));
                //     Brain.Points[id] = newPoint;
                //     if (newPoint.Item2 <= 0)
                //     {
                //         Brain.Points.Remove(id);
                //         _inactiveEmitters.Remove(id);
                //     }
                // }
            }
        }

        void OnHearSound(SoundEmission sound)
        {
            if (!_tags.Contains(sound.Tag)) return;
            
            if (_inactiveEmitters.Contains(sound.EmitterId)) _inactiveEmitters.Remove(sound.EmitterId);

            if (sound.Volume < VolumeThreshold) return;

            float certainty = 0f;

            if (Brain.Points.TryGetValue(sound.EmitterId, out var point)) certainty = Mathf.Min(1f, point.Item2 + sound.Volume * 0.1f);
            
            Brain.AddPoint(sound.EmitterId, sound.Position(), certainty);
        }

        void OnStopHearingSound(SoundEmission sound)
        {
            if (!_tags.Contains(sound.Tag)) return;

            if (!_inactiveEmitters.Contains(sound.EmitterId)) _inactiveEmitters.Add(sound.EmitterId);
            
            // _inactiveEmitters.Add(sound.EmitterId);
        }
    }
}