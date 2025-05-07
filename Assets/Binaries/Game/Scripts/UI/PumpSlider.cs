using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class PumpSlider : Slider
    {
        public UnityEvent<float> OnPump = new UnityEvent<float>();

        private bool isReloading = false;
        private float reloadSpeed = 1f;

        public bool IsReloading { get { return isReloading; } }
        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);

            this.interactable = false;
            isReloading = true;

            //Debug.Log("Value : " + value);
            OnPump?.Invoke(value);
        }

        protected override void Update()
        {
            base.Update();

            if (isReloading)
            {
                if (value == minValue)
                {
                    this.interactable = true;
                    isReloading = false;
                }

                value -= Time.deltaTime * reloadSpeed;

            }
        }
    }
}
