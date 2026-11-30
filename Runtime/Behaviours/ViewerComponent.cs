using System;
using System.Collections.Generic;
using HunterAllen.Utility;

#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [DefaultExecutionOrder(-2)]
    public class ViewerComponent : MonoBehaviour
    {
        #if ODIN_INSPECTOR
        [BoxGroup("Components")]
        #endif
        [SerializeField]
        Transform _eyeTransform;

        #if ODIN_INSPECTOR
        [BoxGroup("Vision")]
        #endif
        [SerializeField]
        float _fieldOfView = 90f;

        #if ODIN_INSPECTOR
        [BoxGroup("Vision")]
        #endif
        public float MaxDistance = 50f;

        #if ODIN_INSPECTOR
        [BoxGroup("Vision")]
        #endif
        public LayerMask LineOfSightLayer = 1;

        #if ODIN_INSPECTOR
        [BoxGroup("Vision")]
        #endif
        [SerializeField]
        List<string> _tags = new() { "Target" } ;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        #endif
        [Range(0.001f, 5f)]
        [SerializeField]
        [Tooltip("How fast certainty builds up.")]
        float _confirmationSpeed = 2f;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        #endif
        [Range(0.001f, 1f)]
        [SerializeField]
        [Tooltip("How certain a viewer needs to be that it's seeing something.")]
        float _certaintyThreshold = 0.125f;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        #endif
        [SerializeField]
        AnimationCurve _certaintyOverDistance;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        #endif
        [SerializeField]
        AnimationCurve _certaintyOverViewAngle;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        #endif
        [SerializeField]
        [Tooltip("How fast the enemy loses certainty.")]
        AnimationCurve _lossOfCertaintyOverCertainty;

        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        [ShowInInspector]
        [ReadOnly]
        #endif
        public Dictionary<ViewableComponent, float> Certainties { get; set; } = new();
        #if ODIN_INSPECTOR
        [BoxGroup("Brain")]
        [ShowInInspector]
        [ReadOnly]
        #endif
        public Dictionary<ViewableComponent, bool> IsVisible { get; set; } = new();

        Vector3 _directionToTarget;
        /// <summary>
        /// 1 - (FOV / 180)
        /// </summary>
        float _dotThreshold;

        internal List<ViewableComponent> _viewables = new();

        /// <summary>
        /// Called when certainty of a viewable goes over 0.1
        /// </summary>
        public event Action<ViewableComponent> OnViewableSeen;
        /// <summary>
        /// Called when certainty of a viewable goes under 0.1
        /// </summary>
        public event Action<ViewableComponent> OnViewableLost;

        void OnEnable()
        {
            _dotThreshold = 1f - (_fieldOfView / 180f);
            VisualComponentsManager.Register(this);
        }
        void OnDisable()
        {
            VisualComponentsManager.Deregister(this);
        }

        public void Check(ViewableComponent viewableComponent)
        {
            if (viewableComponent == null) return;

           if (!IsVisible.ContainsKey(viewableComponent)) IsVisible[viewableComponent] = false;
            _directionToTarget = (viewableComponent.transform.position - _eyeTransform.position).normalized;

            // Can't see target
            if (!TargetInViewFrustum(out float dotResult) || !TargetInLineOfSight(out float distanceToTarget))
            {
                var certainty = Certainties[viewableComponent];
                if (certainty > 0)
                {
                    certainty -= _lossOfCertaintyOverCertainty.Evaluate(certainty) * Time.deltaTime;
                    certainty = Mathf.Max(0f, certainty);
                }
                Certainties[viewableComponent] = certainty;

                if (IsVisible[viewableComponent])
                {
                    OnViewableLost?.Invoke(viewableComponent);
                    IsVisible[viewableComponent] = false;
                }
                return;
            }

            CalculateCertainty(viewableComponent, dotResult, distanceToTarget);

            if (Certainties[viewableComponent] >= _certaintyThreshold && !IsVisible[viewableComponent])
            {
                OnViewableSeen?.Invoke(viewableComponent);
                IsVisible[viewableComponent] = true;
            }

            #if UNITY_EDITOR
            Debug.DrawRay(_eyeTransform.position, _directionToTarget * distanceToTarget, Color.Lerp(Color.red, Color.green, dotResult));
            #endif
        }
        
        internal void TryRegisterViewable(ViewableComponent viewableComponent)
        {
            if (!_tags.Contains(viewableComponent.Tag) || _viewables.Contains(viewableComponent)) return;
            _viewables.Add(viewableComponent);
            Certainties.Add(viewableComponent, 0f);
        }
        internal void TryDeregisterViewable(ViewableComponent viewableComponent)
        {
            if (!_tags.Contains(viewableComponent.Tag) || !_viewables.Contains(viewableComponent)) return;
            _viewables.Remove(viewableComponent);
            Certainties.Remove(viewableComponent);
        }

        #region Calculations
        bool TargetInViewFrustum(out float dotResult)
        {
            dotResult = Vector3.Dot(_eyeTransform.forward, _directionToTarget);
            return dotResult > _dotThreshold;
        }
        bool TargetInLineOfSight(out float distanceToTarget)
        {
            if (!Physics.Raycast(_eyeTransform.position, _directionToTarget, out RaycastHit hit, MaxDistance, LineOfSightLayer, QueryTriggerInteraction.Ignore) ||
                !hit.collider.gameObject.TryGetComponent(out ViewableComponent viewable))
            {
                distanceToTarget = float.MaxValue;
                return false;
            }

            distanceToTarget = hit.distance;
            return _tags.Contains(viewable.Tag);
        }

        /// <summary>
        /// Add certainty of the target's whereabouts based on how visible the target is to the enemy
        /// </summary>
        void CalculateCertainty(ViewableComponent viewableComponent, float dotResult, float distanceToTarget)
        {
            var current = Certainties[viewableComponent];

            current +=
                _certaintyOverDistance.Evaluate(distanceToTarget / MaxDistance)
                * _certaintyOverViewAngle.Evaluate(CorrectedDotResult(dotResult))
                * Time.deltaTime * _confirmationSpeed;
            current = Mathf.Min(current, 1f);

            Certainties[viewableComponent] = current;
        }

        float _previousFov;
        float _fovToDotValue;
        /// <summary>
        /// Clamps dotResult to be between 0 and 1 based on fieldOfView.
        /// </summary>
        float CorrectedDotResult(float dotResult)
        {
            if (_previousFov != _fieldOfView)
            {
                _previousFov = _fieldOfView;
                _fovToDotValue = 1f - _fieldOfView / 180f;
            }

            return Mathf.Clamp01(Mathf.InverseLerp(_fovToDotValue, 1f, dotResult));
        }
        #endregion
    }
}