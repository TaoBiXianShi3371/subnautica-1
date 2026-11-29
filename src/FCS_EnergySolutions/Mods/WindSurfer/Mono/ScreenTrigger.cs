using UnityEngine;
using UnityEngine.EventSystems;

namespace FCS_EnergySolutions.Mods.WindSurfer.Mono
{
    public class ScreenTrigger : uGUI_InputGroup, IEventSystemHandler, uGUI_IButtonReceiver, IPointerHoverHandler
    {
        private float terminationSqrDistance = 4f;
        private Player player;
        private RectTransform rt;


        protected override void Awake()
        {
            base.Awake();
            rt = GetComponent<RectTransform>();
            terminationSqrDistance = Mathf.Pow(3f, 2f);
        }


        protected override void Update()
        {
            base.Update();

            if (base.focused && this.player != null && (this.player.transform.position - rt.position).sqrMagnitude >=
                this.terminationSqrDistance)
            {
                base.Deselect(null);
            }
        }

        public override void OnSelect(bool lockMovement)
        {
            base.OnSelect(lockMovement);
            this.player = Player.main;
        }

        public override void OnDeselect()
        {
            base.OnDeselect();
            this.player = null;
        }

        public void OnPointerHover(PointerEventData eventData)
        {
            if (base.enabled && !base.selected)
            {
#if SUBNAUTICA
                HandReticle.main.SetTextRaw(HandReticle.TextType.Hand, "Use Terminal");
                HandReticle.main.SetTextRaw(HandReticle.TextType.HandSubscript, string.Empty);
#else
                HandReticle.main.SetTextRaw(HandReticle.TextType.Use, "Use Terminal");
#endif
                HandReticle.main.SetIcon(HandReticle.IconType.Interact);
            }
        }

        public bool OnButtonDown(GameInput.Button button)
        {
            if (button == GameInput.Button.UICancel)
            {
                base.Deselect(null);
                return true;
            }

            return false;
        }
    }
}