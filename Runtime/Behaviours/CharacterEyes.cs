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

        HashSet<ViewableComponent> _lost = new();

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

                if (!Brain.Points.TryGetValue(id, out var point) || _lost.Contains(viewable)) continue;
                
                if (point.Item1 != viewable.transform.position || point.Item2 != Eyes.Certainties[viewable])
                {
                    Brain.Points[id] = (viewable.transform.position, Eyes.Certainties[viewable]);
                    
                    if (Brain.CurrentPointId == id)
                    {
                        Brain.Point = viewable.transform.position;
                    }
                }
            }

            #if UNITY_6000_0_OR_NEWER
            _lost.RemoveWhere(x => !Brain.Points.ContainsKey(x.GetEntityId().ToString()));
            #else
            _lost.RemoveWhere(x => !Brain.Points.ContainsKey(x.GetInstanceID().ToString()));
            #endif
        }

        void OnViewableSeen(ViewableComponent component)
        {
            #if UNITY_6000_0_OR_NEWER
            var id = component.GetEntityId().ToString();
            #else
            var id = component.GetInstanceID().ToString();
            #endif
            
            _lost.Remove(component);
            
            Brain.AddPoint(id, component.transform.position, Eyes.Certainties[component]);
        }

        void OnViewableLost(ViewableComponent component)
        {
            #if UNITY_6000_0_OR_NEWER
            var id = component.GetEntityId().ToString();
            #else
            var id = component.GetInstanceID().ToString();
            #endif

            _lost.Add(component);

            // Brain.ConvertToInstance(id);
        }
    }
}