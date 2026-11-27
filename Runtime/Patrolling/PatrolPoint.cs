using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class PatrolPoint : MonoBehaviour
    {
        public List<PatrolPoint> SurroundingPoints = new();

        #if UNITY_EDITOR
        [Button]
        void PutOnGround()
        {
            if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit)) return;

            transform.position = hit.point;
        }

        [Button]
        void GetNearbyPatrolPoints(float radius = 20, float yLevelRange = 1)
        {
            SurroundingPoints.Clear();

            foreach (PatrolPoint point in FindObjectsByType(typeof(PatrolPoint), FindObjectsSortMode.None))
            {
                if (point == this) continue;
                if (Vector3.Distance(transform.position, point.transform.position) < radius && Mathf.Abs(transform.position.y - point.transform.position.y) < yLevelRange)
                {
                    SurroundingPoints.Add(point);
                }
            }
        }

        [Button("Manual Validation")]
        void OnValidate()
        {
            SurroundingPoints.ForEach(p =>
            {
                if (!p.SurroundingPoints.Contains(this))
                {
                    p.SurroundingPoints.Add(this);
                }
            });
            
            foreach (var point in SurroundingPoints)
            {
                if (point == this)
                {
                    SurroundingPoints.Remove(point);
                    return;
                }
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            
            foreach (var point in SurroundingPoints)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(point.transform.position, 0.25f);
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, point.transform.position);
            }
        }
        #endif
    }
}