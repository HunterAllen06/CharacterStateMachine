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
        static List<ViewableComponent> _viewables = new();

        #region Register/Deregister
        internal static void Register(ViewerComponent viewerComponent)
        {
            if (!Application.isPlaying) return;
            Instance.RegisterViewer(viewerComponent);
        }
        internal static void Register(ViewableComponent viewableComponent)
        {
            if (!Application.isPlaying) return;
            Instance.RegisterViewable(viewableComponent);
        }
        internal static void Deregister(ViewerComponent viewerComponent)
        {
            if (!Application.isPlaying) return;
            Instance.DeregisterViewer(viewerComponent);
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

        void RegisterViewer(ViewerComponent viewerComponent)
        {
            foreach (var viewable in _viewables)
            {
                viewerComponent.TryRegisterViewable(viewable);
            }
            _viewers.Add(viewerComponent);
        }
        void RegisterViewable(ViewableComponent viewableComponent)
        {
            foreach (var viewer in _viewers)
            {
                viewer.TryRegisterViewable(viewableComponent);
            }
            _viewables.Add(viewableComponent);
        }
        void DeregisterViewer(ViewerComponent viewerComponent)
        {
            foreach (var viewable in _viewables)
            {
                viewerComponent.TryDeregisterViewable(viewable);
            }
            _viewers.Remove(viewerComponent);
        }
        void DeregisterViewable(ViewableComponent viewableComponent)
        {
            foreach (var viewer in _viewers)
            {
                viewer.TryDeregisterViewable(viewableComponent);
            }
            _viewables.Remove(viewableComponent);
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