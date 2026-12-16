using System.Collections.Generic;
using HunterAllen.StateMachine;
using HunterAllen.Utility;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Patrol : CharacterMovementState
    {
        public PatrolPoint CurrentPatrolPoint;
        Queue<PatrolPoint> VisitedPoints = new();

        public CharacterState_Patrol(ICharacterStateMachine context) : base(context)
        {
            
        }

        public override Vector3 ProvidePosition()
        {
            var point = GetRandomPatrolPoint();
            return point ? point.transform.position : _agent.nextPosition;
        }

        public override bool DestinationCondition() => Vector3.Distance(_agent.transform.position, CurrentPatrolPoint ? CurrentPatrolPoint.transform.position : _agent.destination) < 1f;

        PatrolPoint GetRandomPatrolPoint()
        {
            if (CurrentPatrolPoint == null) return null;
            foreach (var p in CurrentPatrolPoint.SurroundingPoints)
            {
                if (!VisitedPoints.Contains(p))
                {
                    VisitedPoints.Enqueue(p);
                    if (VisitedPoints.Count > 8) VisitedPoints.Dequeue();
                    CurrentPatrolPoint = p;
                    return p;
                }
            }

            foreach (var p in CurrentPatrolPoint.SurroundingPoints)
            {
                foreach (var p2 in p.SurroundingPoints)
                {
                    if (!VisitedPoints.Contains(p2))
                    {
                        VisitedPoints.Enqueue(p2);
                        if (VisitedPoints.Count > 8) VisitedPoints.Dequeue();
                        CurrentPatrolPoint = p2;
                        return p2;
                    }
                }
            }

            VisitedPoints.Clear();
            return CurrentPatrolPoint;
        }
    }
}