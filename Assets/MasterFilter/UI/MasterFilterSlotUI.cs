using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterFilter.UI
{
    public class MasterFilterSlotUI : SlotUIBase
    {
        public int slotIndex;
        public GameObject chooseButton;
        public GameObject clearButton;
        public GameObject backgroundObject;
        public GameObject noFilterObject;
        public ColorReplacer colorReplacer;
        public SpriteRenderer ActiveBorder;

        public float feedbackDuration = 0.6f;
        public float blinkInterval = 0.07f;
        public float shakeIntensity = 0.12f;
        public float shakeDuration = 0.18f;

        private static Shader _cachedGradientShader;
        private ObjectFilteringCD _lastFilter;
        private Coroutine _feedbackRoutine;
        private Vector3 originalLocalPosition;
        private Vector3 originalLocalScale;
        private Color originalActiveBorderColor;

        protected override void Awake()
        {
            if (hoverBorder != null) hoverBorder.gameObject.SetActive(false);
            if (ActiveBorder != null) ActiveBorder.gameObject.SetActive(false);
            if (highlightBorder != null) highlightBorder.gameObject.SetActive(false);
            if (backgroundObject != null) backgroundObject.SetActive(true);
            if (noFilterObject != null) noFilterObject.SetActive(false);

            originalLocalPosition = transform.localPosition;
            originalLocalScale = transform.localScale;
            if (ActiveBorder != null)
                originalActiveBorderColor = ActiveBorder.color;

            if (_cachedGradientShader == null)
                _cachedGradientShader = Shader.Find("Amplify/UISpriteColorReplace");

            if (icon != null && icon.sharedMaterial != null && _cachedGradientShader != null)
                icon.sharedMaterial.shader = _cachedGradientShader;

            if (colorReplacer == null && icon != null)
                colorReplacer = icon.GetComponent<ColorReplacer>();
        }

        public void SetFilter(FilterType type, ObjectID id, int variation)
        {
            _lastFilter = new ObjectFilteringCD
            {
                filterType = type,
                filterObject = id,
                filterVariation = variation
            };
            UpdateSlot();
            ResetFeedbackVisual();
        }

        public void ClearFilter()
        {
            _lastFilter = default;
            UpdateSlot();
            ResetFeedbackVisual();
        }

        public override void UpdateSlot()
        {
            if (icon == null) return;

            if (_lastFilter.filterObject == ObjectID.None)
            {
                if (noFilterObject != null) noFilterObject.SetActive(true);
                icon.sprite = null;
                if (backgroundObject != null) backgroundObject.SetActive(true);
                return;
            }

            ObjectInfo objectInfo;
            if (!PugDatabase.TryGetObjectInfo(_lastFilter.filterObject, out objectInfo, _lastFilter.filterVariation) || objectInfo.icon == null)
            {
                if (noFilterObject != null) noFilterObject.SetActive(false);
                SetMissingIcon();
                if (backgroundObject != null) backgroundObject.SetActive(true);
                return;
            }

            if (noFilterObject != null) noFilterObject.SetActive(false);

            ContainedObjectsBuffer containedObjectsBuffer = new ContainedObjectsBuffer
            {
                objectData = new ObjectDataCD
                {
                    objectID = _lastFilter.filterObject,
                    variation = _lastFilter.filterVariation
                }
            };

            Sprite iconOverride = Manager.ui.itemOverridesTable.GetIconOverride(containedObjectsBuffer.objectData, false);
            icon.sprite = (iconOverride != null) ? iconOverride : objectInfo.icon;

            Manager.ui.ApplyAnyIconGradientMap(containedObjectsBuffer, icon);

            if (colorReplacer != null)
                colorReplacer.UpdateColorReplacerFromObjectData(containedObjectsBuffer);

            if (backgroundObject != null) backgroundObject.SetActive(false);
        }

        public bool TryGetFilteredObject(out ObjectID filteredObjectID, out int filterVariation)
        {
            filteredObjectID = ObjectID.None;
            filterVariation = 0;
            bool flag = _lastFilter.filterType != FilterType.None && _lastFilter.filterObject != ObjectID.None;
            if (flag)
            {
                filteredObjectID = _lastFilter.filterObject;
                filterVariation = _lastFilter.filterVariation;
            }
            return flag;
        }

        public override TextAndFormatFields GetHoverTitle()
        {
            TextAndFormatFields textAndFormatFields = new TextAndFormatFields();
            ObjectID objectID;
            int num;
            if (TryGetFilteredObject(out objectID, out num))
                textAndFormatFields.text = "WhitelistObjectFiltering";
            else
                textAndFormatFields.text = "NoFilter";
            return textAndFormatFields;
        }

        public override List<TextAndFormatFields> GetHoverDescription()
        {
            ObjectID objectID;
            int num;
            TextAndFormatFields textAndFormatFields;
            if (TryGetFilteredObject(out objectID, out num))
            {
                textAndFormatFields = new TextAndFormatFields
                {
                    text = "WhitelistObjectFilteringDesc",
                    color = Color.white * 0.99f
                };
            }
            else
            {
                textAndFormatFields = new TextAndFormatFields
                {
                    text = "NoFilterDesc",
                    color = Color.white * 0.99f
                };
            }
            return new List<TextAndFormatFields> { textAndFormatFields };
        }

        public override void OnSelected()
        {
            base.OnSelectSlot();
        }

        public override void OnDeselected(bool playEffect = true)
        {
            base.OnDeselectSlot();
        }

        public void OnChooseClicked()
        {
            MasterFilterUI.Instance.ActivatePicking(slotIndex);
        }

        public void OnClearClicked()
        {
            MasterFilterUI.Instance.ClearFilterAt(slotIndex);
        }

        public void PlayNegativeFeedback()
        {
            if (ActiveBorder == null) return;

            ResetFeedbackVisual();
            if (_feedbackRoutine != null)
                StopCoroutine(_feedbackRoutine);
            _feedbackRoutine = StartCoroutine(NegativeFeedbackRoutine(feedbackDuration, blinkInterval, shakeIntensity, shakeDuration));
        }

        public void ResetFeedbackVisual()
        {
            if (ActiveBorder != null)
            {
                ActiveBorder.color = originalActiveBorderColor;
                ActiveBorder.gameObject.SetActive(false);
            }
            transform.localPosition = originalLocalPosition;
            transform.localScale = originalLocalScale;
        }

        private IEnumerator NegativeFeedbackRoutine(float duration, float interval, float shakePower, float shakeTime)
        {
            Vector3 originalPos = originalLocalPosition;

            float shakeElapsed = 0f;
            while (shakeElapsed < shakeTime)
            {
                Vector3 offset = new Vector3(Random.Range(-shakePower, shakePower), Random.Range(-shakePower, shakePower), 0f);
                transform.localPosition = originalPos + offset;
                shakeElapsed += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = originalPos;

            ActiveBorder.gameObject.SetActive(true);
            float elapsed = 0f;
            bool visible = true;

            while (elapsed < duration)
            {
                ActiveBorder.color = visible ? Color.red : originalActiveBorderColor;
                visible = !visible;
                elapsed += interval;
                yield return new WaitForSeconds(interval);
            }

            ResetFeedbackVisual();
            _feedbackRoutine = null;
        }

        private void OnMouseEnter()
        {
            if (hoverBorder != null) hoverBorder.gameObject.SetActive(true);
        }

        private void OnMouseExit()
        {
            if (hoverBorder != null) hoverBorder.gameObject.SetActive(false);
        }
    }
}