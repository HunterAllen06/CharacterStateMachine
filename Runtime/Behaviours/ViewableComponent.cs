using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    [DefaultExecutionOrder(-1)]
    public class ViewableComponent : MonoBehaviour
    {
        public string Tag = "Target";
        
        void OnEnable()
        {
            VisualComponentsManager.Register(this);
        }
        void OnDisable()
        {
            VisualComponentsManager.Deregister(this);
        }
    }
}