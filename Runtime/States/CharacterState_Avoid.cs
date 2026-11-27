using System.Collections.Generic;
using HunterAllen.StateMachine;
using HunterAllen.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Avoid : CharacterMovementState
    {
        Character_WanderContext _wanderContext;
        Character_TargetDetectionContext _targetDetectionContext;

        float _elapsedTime;
        float _timeAwayFromTarget;
        float _cooldown;
        float _distanceToTarget;

        public CharacterState_Avoid(ICharacterStateMachine context, Character_WanderContext wanderContext, Character_TargetDetectionContext targetDetectionContext) : base(context)
        {
            _wanderContext = wanderContext;
            _targetDetectionContext = targetDetectionContext;
        }
    
        public override void OnEnterState()
        {
            base.OnEnterState();
            
            _timeAwayFromTarget = 0f;
            _cooldown = 0f;
            _context.Agent.isStopped = false;
        }
        public override void OnUpdateState()
        {
            // _targetDetectionContext.AssignClosestAvailableTarget();

            if (_context.Target == null)
            {
                _timeAwayFromTarget += Time.deltaTime;
                return;
            }
            else if (_timeAwayFromTarget > 0f)
            {
                _timeAwayFromTarget = 0f;
            }
            
            if (_cooldown > 0)
            {
                _cooldown -= Time.deltaTime;
                return;
            }
    
            _context.Agent.SetDestination(ProvidePosition());
            _distanceToTarget = _context.Agent.GetPathDistanceNonAlloc(_context.Target.position);
            _cooldown = 0.6f;
        }

        public override Vector3 ProvidePosition() => FindEscapePosition(_context.Agent.transform.position - _context.Target.position);
        public override bool DestinationCondition() => _distanceToTarget >= _targetDetectionContext.TargetInterestRange + 1 || _timeAwayFromTarget > 0.5f;

        Vector3 _directEscape;
        NavMeshHit _directHit;
        Vector3 _rightDirection;
        Vector3[] _escapeDirections;
        Vector3 _attemptedEscape;
        NavMeshHit _attemptedHit;
        NavMeshHit _furthestHit;
        float _furthestDistance;
        Vector3 FindEscapePosition(Vector3 directionFromTarget)
        {
            _directEscape = _context.Agent.transform.position + directionFromTarget.normalized * _wanderContext.WanderRadius;
            NavMesh.SamplePosition(_directEscape, out _directHit, _wanderContext.WanderRadius, NavMesh.AllAreas);

            _rightDirection = Vector3.Cross(Vector3.up, directionFromTarget.normalized).normalized;
            _escapeDirections = new Vector3[]
            {
                _rightDirection,
                -_rightDirection,
                directionFromTarget.normalized,
                -directionFromTarget.normalized
            };

            _furthestDistance = 0f;
            _furthestHit = new();

            foreach (Vector3 direction in _escapeDirections)
            {
                _attemptedEscape = _context.Agent.transform.position + direction * _wanderContext.WanderRadius;

                if (NavMesh.SamplePosition(_attemptedEscape, out _attemptedHit, _wanderContext.WanderRadius, NavMesh.AllAreas))
                {
                    if (Vector3.Distance(_context.Target.position, _attemptedHit.position) >= _furthestDistance)
                    {
                        _furthestDistance = Vector3.Distance(_context.Target.position, _attemptedHit.position);
                        _furthestHit = _attemptedHit;
                    }
                }
            }

            if (_furthestHit.hit)
            {
                if (_directHit.hit)
                {
                    // If a direct escape isn't the best route
                    if (_context.Agent.GetPathDistanceNonAlloc(_directHit.position) < _furthestDistance)
                    {
                        return _furthestHit.position;
                    }
                }
                else
                {
                    return _furthestHit.position;
                }
            }
            // If a direct escape is available
            if (_directHit.hit)
            {
                return _directHit.position;
            }

            return _context.Agent.transform.position + directionFromTarget.normalized * 0.1f;
        }

#if UNITY_EDITOR
        public void DrawGizmos()
        {
            Gizmos.color = Color.green;

            foreach (var direction in _escapeDirections)
            {
                Gizmos.DrawLine(_context.Agent.transform.position, _context.Agent.transform.position + direction);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(_furthestHit.position, 1f);
        }
#endif
    }
}