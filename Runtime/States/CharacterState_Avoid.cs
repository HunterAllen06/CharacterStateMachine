using System.Collections.Generic;
using HunterAllen.StateMachine;
using HunterAllen.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Avoid : CharacterMovementState
    {
        CharacterBrain _brain;

        float _escapeDistance;
        float _recalculateInterval;
        float _distanceToTarget;
        bool _forgetPointOnExitState = true;

        public CharacterState_Avoid(ICharacterStateMachine context, CharacterBrain brain, float escapeDistance, float recalculateInterval) : base(context)
        {
            _brain = brain;
            _escapeDistance = escapeDistance;
            _recalculateInterval = recalculateInterval;
        }

        public void SetEscapeDistance(float distance = 10f) => _escapeDistance = distance;
        public void SetForgetPointOnExitState(bool value = true) => _forgetPointOnExitState = value;
    
        public override void OnEnterState()
        {
            base.OnEnterState();
        }
        float _nextTime;
        public override void OnUpdateState()
        {
            if (Time.time < _nextTime) return;
            _nextTime = Time.time + _recalculateInterval;
            _agent.SetDestination(ProvidePosition());
            _distanceToTarget = _agent.GetPathDistanceNonAlloc(_brain.CurrentPoint.ClosestPointOnNavMesh());
        }
        public override void OnExitState()
        {
            if (_forgetPointOnExitState && _brain.HasCurrentPoint.EvaluateCondition())
            {
                _brain.MarkAsVisited(_brain.CurrentPointId);
            }
        }

        public override Vector3 ProvidePosition() => FindEscapePosition((_agent.transform.position - _brain.CurrentPoint).normalized);
        public override bool DestinationCondition() => !_brain.HasCurrentPoint.EvaluateCondition() || _distanceToTarget >= _escapeDistance || Vector3.Distance(_agent.transform.position, _furthestHit.position) < 1f;

        Vector3 _rightDirection;
        Vector3[] _escapeDirections;
        Vector3 _attemptedEscape;
        NavMeshHit _attemptedHit;
        NavMeshHit _furthestHit;
        float _furthestDistance;
        Vector3 FindEscapePosition(Vector3 directionFromTarget)
        {
            _rightDirection = Vector3.Cross(Vector3.up, directionFromTarget).normalized;
            _escapeDirections = new Vector3[]
            {
                directionFromTarget,
                _rightDirection,
                -_rightDirection,
                -directionFromTarget,
            };

            _furthestDistance = 0f;
            _furthestHit = new();

            foreach (Vector3 direction in _escapeDirections)
            {
                _attemptedEscape = _agent.transform.position + direction * _escapeDistance;

                NavMeshPath path = new();
                var filter = new NavMeshQueryFilter() { agentTypeID = _agent.agentTypeID, areaMask = NavMesh.AllAreas };
                
                if (NavMesh.SamplePosition(_attemptedEscape, out _attemptedHit, _escapeDistance, NavMesh.AllAreas) &&
                    NavMesh.CalculatePath(_agent.transform.position, _attemptedHit.position, filter, path) &&
                    path.status == NavMeshPathStatus.PathComplete)
                {
                    var distance = Vector3.Distance(_brain.CurrentPoint, _attemptedHit.position);
                    if (distance >= _furthestDistance)
                    {
                        _furthestDistance = distance;
                        _furthestHit = _attemptedHit;
                    }
                }
            }

            if (_furthestHit.hit)
            {
                return _furthestHit.position;
            }

            return _agent.transform.position + directionFromTarget * 1f;
        }

#if UNITY_EDITOR
        public void DrawGizmos()
        {
            Gizmos.color = Color.green;

            foreach (var direction in _escapeDirections)
            {
                Gizmos.DrawLine(_agent.transform.position, _agent.transform.position + direction);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(_furthestHit.position, 1f);
        }
#endif
    }
}