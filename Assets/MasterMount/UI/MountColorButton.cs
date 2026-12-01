using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;
using Pug.Sprite;
using MasterMount.Core;

namespace MasterMount.UI
{
    public class MountColorButton : ButtonUIElement
    {
        [Header("Mount Color")]
        public SpriteRenderer currentIcon;
        public SpriteRenderer pressedIcon;
        public GameObject selectedMarker;
        public int maxColor = 5;

        private static Shader _cachedGradientShader;
        private Cattle _cachedMount;
        private ObjectID _lastObjectID = ObjectID.None;
        private int _lastVariation = -1;

        protected override void Awake()
        {
            base.Awake();

            if (_cachedGradientShader == null)
                _cachedGradientShader = Shader.Find("Amplify/UISpriteColorReplace");

            if (_cachedGradientShader != null)
            {
                if (currentIcon != null && currentIcon.sharedMaterial != null)
                    currentIcon.sharedMaterial.shader = _cachedGradientShader;

                if (pressedIcon != null && pressedIcon.sharedMaterial != null)
                    pressedIcon.sharedMaterial.shader = _cachedGradientShader;
            }
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            RefreshIcon();
        }

        public void OnColorClicked()
        {
            Cattle mount = ResolveMount();
            if (mount == null) return;

            int next = (mount.variation + 1) % maxColor;
            mount.SetVariation(next);

            AudioManager.SfxUI(SfxID.FIXME_menu_select, 1f, true, 1f, 0.15f, true, true, 0f);
        }

        public override void OnSelected()
        {
            base.OnSelected();
            if (selectedMarker != null) selectedMarker.SetActive(true);
        }

        public override void OnDeselected(bool playEffect = false)
        {
            base.OnDeselected(playEffect);
            if (selectedMarker != null) selectedMarker.SetActive(false);
        }

        public override TextAndFormatFields GetHoverTitle()
        {
            return new TextAndFormatFields
            {
                text = "MasterMount/ColorMount"
            };
        }

        public override List<TextAndFormatFields> GetHoverDescription()
        {
            return new List<TextAndFormatFields>
            {
                new TextAndFormatFields
                {
                    text = "MasterMount/ChangeColorMount",
                    color = Color.white * 0.95f
                }
            };
        }

        public override HoverWindowAlignment GetHoverWindowAlignment()
        {
            return HoverWindowAlignment.BOTTOM_RIGHT_OF_SCREEN;
        }

        private void RefreshIcon()
        {
            Cattle mount = ResolveMount();
            if (mount == null) return;

            ObjectInfo info = mount.objectInfo;
            if (info == null) return;

            int variation = mount.variation;
            if (info.objectID == _lastObjectID && variation == _lastVariation) return;

            _lastObjectID = info.objectID;
            _lastVariation = variation;

            if (info.icon != null)
            {
                if (currentIcon != null) currentIcon.sprite = info.icon;
                if (pressedIcon != null) pressedIcon.sprite = info.icon;
            }

            ContainedObjectsBuffer contained = new ContainedObjectsBuffer
            {
                objectData = new ObjectDataCD
                {
                    objectID = info.objectID,
                    variation = variation
                }
            };

            if (currentIcon != null)
                Manager.ui.ApplyAnyIconGradientMap(contained, currentIcon);

            if (pressedIcon != null)
                Manager.ui.ApplyAnyIconGradientMap(contained, pressedIcon);

            MountVariationApplier.Apply(mount, variation);
        }

        private Cattle ResolveMount()
        {
            PlayerController player = Manager.main != null ? Manager.main.player : null;
            if (player == null) return null;

            Cattle direct = player.activeMount;
            if (direct != null) { _cachedMount = direct; return direct; }

            if (_cachedMount != null
                && _cachedMount.entity != Entity.Null
                && _cachedMount.IsMount())
            {
                ControlledByOtherEntityCD cboe;
                if (EntityUtility.TryGetComponentData<ControlledByOtherEntityCD>(
                        _cachedMount.entity, _cachedMount.world, out cboe)
                    && cboe.controlledByEntity == player.entity)
                    return _cachedMount;
            }

            _cachedMount = null;
            return null;
        }
    }
}