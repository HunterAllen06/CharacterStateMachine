using System;
using System.Collections.Generic;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [DefaultExecutionOrder(-1)]
    public class VisualComponentsManager : MonoBehaviour
    {
        public static VisualComponentsManager Instance => _instance ??= new GameObject("VisualComponentsManager").AddComponent<VisualComponentsManager>();
        static VisualComponentsManager _instance;

        static List<ViewerComponent> _viewers = new();

        #region Register/Deregister
        internal static void Register(ViewerComponent visionComponent)
        {
            if (!Application.isPlaying) return;
            Instance.RegisterViewer(visionComponent);
        }

        internal static void Register(ViewableComponent viewableComponent)
        {
            if (!Application.isPlaying) return;
            Instance.RegisterViewable(viewableComponent);
        }

        internal static void Deregister(ViewerComponent visionComponent)
        {
            if (!Application.isPlaying) return;
            Instance.DeregisterViewer(visionComponent);
        }

        internal static void Deregister(ViewableComponent viewableComponent)
        {
            if (!Application.isPlaying) return;
            Instance.DeregisterViewable(viewableComponent);
        }

        void OnEnable()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }
        void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        void RegisterViewer(ViewerComponent visionComponent)
        {
            if (!Application.isPlaying || _viewers.Contains(visionComponent)) return;
            _viewers.Add(visionComponent);
        }
        void RegisterViewable(ViewableComponent viewableComponent)
        {
            foreach (var viewer in _viewers)
            {
                viewer.TryRegisterViewable(viewableComponent);
            }
        }
        void DeregisterViewer(ViewerComponent visionComponent)
        {
            if (!Application.isPlaying || !_viewers.Contains(visionComponent)) return;
            _viewers.Remove(visionComponent);
        }
        void DeregisterViewable(ViewableComponent viewableComponent)
        {
            foreach (var viewer in _viewers)
            {
                viewer.TryDeregisterViewable(viewableComponent);
            }
        }
        #endregion

        void Update()
        {
            HandleViewers();
        }

        void HandleViewers()
        {
            foreach (var viewer in _viewers)
            {
                HandleViewables(viewer);
            }
        }

        void HandleViewables(ViewerComponent viewer)
        {
            foreach (var viewable in viewer._viewables)
            {
                var distance = Vector3.Distance(viewer.transform.position, viewable.transform.position);
                if (distance > viewer.MaxDistance) continue;
                viewer.Check(viewable);
            }
        }
    }
}