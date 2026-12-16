using System;
using System.Collections.Generic;
using System.Linq;
using HunterAllen.StateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public class CharacterBrain
    {
        public string CurrentPointId;
        public Vector3 CurrentPoint => Point;
        public Vector3 Point;
        public float CertaintyThreshold = 0.1f;

        public Dictionary<string, (Vector3, float)> Points = new();

        public List<ICharacterBrainUser> Users = new();

        public event Action<Vector3> OnInterest;
        public Condition HasCurrentPoint;

        public CharacterBrain(params ICharacterBrainUser[] users)
        {
            CertaintyThreshold = 0.1f;
            HasCurrentPoint = new(() => CurrentPoint != default);
            
            foreach (var user in users)
            {
                user.Initialize(this);
                AddUser(user);
            }
        }
        public CharacterBrain(float certaintyThreshold = 0.1f, params ICharacterBrainUser[] users)
        {
            CertaintyThreshold = certaintyThreshold;
            HasCurrentPoint = new(() => CurrentPoint != default);
            
            foreach (var user in users)
            {
                user.Initialize(this);
                AddUser(user);
            }
        }

        public void Update()
        {
            if (Users == null) return;
            foreach (var user in Users)
            {
                user.Update();
            }
        }

        #region Providers
        internal void AddUser(ICharacterBrainUser user) => Users.Add(user);
        internal void RemoveUser(ICharacterBrainUser user) => Users.Remove(user);
        #endregion

        #region Points
        public void AddPoint(string id, Vector3 point, float certainty)
        {
            if (!Points.ContainsKey(id)) Points.Add(id, (default, default));
            Points[id] = (point, certainty);
            // Instead of limiting like this, it could just be done after performing MarkAsVisited enough times
            Points.OrderByDescending(x => x.Value.Item2);
            Points.EnsureCapacity(5);
            if (FindHighestCertaintyPoint() == point) OnInterest?.Invoke(point);
        }
        public void RemovePoint(string id)
        {
            if (!Points.ContainsKey(id)) return;
            Points.Remove(id);
        }

        public void ConvertToInstance(string id)
        {
            if (!Points.TryGetValue(id, out var point)) return;
            Points[point.Item1.ToString()] = point;
            Points.Remove(id);
        }

        public void MarkAsVisited(string id)
        {
            if (id == null || !Points.ContainsKey(id)) return;
            RemovePoint(id);
            FindHighestCertaintyPoint();
        }

        public Vector3 FindHighestCertaintyPoint()
        {
            Point = default;
            CurrentPointId = null;
            float largestCertainty = 0f;
            var certainty = 0f;

            foreach (var id in Points.Keys)
            {
                certainty = Points[id].Item2;
                if (certainty > CertaintyThreshold && certainty > largestCertainty)
                {
                    CurrentPointId = id;
                    Point = Points[id].Item1;
                    // Transform = t;
                    largestCertainty = certainty;
                }
            }

            return Point;
        }
        #endregion
    }
}