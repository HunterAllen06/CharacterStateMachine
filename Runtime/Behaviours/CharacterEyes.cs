using System;
using System.Collections.Generic;
using HunterAllen.Utility;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public class CharacterEyes : ICharacterBrainUser
    {
        public ViewerComponent Eyes;
        public CharacterBrain Brain { get; set; }

        Dictionary<ViewableComponent, float> _points = new();

        public void _Initialize(CharacterBrain brain)
        {
            Eyes.OnViewableSeen += OnViewableSeen;
            Eyes.OnViewableLost += OnViewableLost;
        }
        public void Update()
        {
            foreach (var viewable in Eyes.Certainties.Keys)
            {
                #if UNITY_6000_0_OR_NEWER
                var id = viewable.GetEntityId().ToString();
                #else
                var id = viewable.GetInstanceID().ToString();
                #endif

                if (!Brain.Points.TryGetValue(id, out var point)) continue;
                
                if (point.Item1 != viewable.transform.position || point.Item2 != Eyes.Certainties[viewable])
                {
                    Brain.Points[id] = (viewable.transform.position, Eyes.Certainties[viewable]);
                    
                    if (Brain.CurrentPointId == id)
                    {
                        Brain.Point = viewable.transform.position;
                    }
                }
            }
        }

        void OnViewableSeen(ViewableComponent component)
        {
            #if UNITY_6000_0_OR_NEWER
            var id = component.GetEntityId().ToString();
            #else
            var id = component.GetInstanceID().ToString();
            #endif
            
            Brain.AddPoint(id, component.transform.position, Eyes.Certainties[component]);
        }

        void OnViewableLost(ViewableComponent component)
        {
            #if UNITY_6000_0_OR_NEWER
            var id = component.GetEntityId().ToString();
            #else
            var id = component.GetInstanceID().ToString();
            #endif

            // Brain.ConvertToInstance(id);
        }
    }
}