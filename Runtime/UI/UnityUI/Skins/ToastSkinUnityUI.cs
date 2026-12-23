using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("Unity UI")]
    [Category("Unity UI")]

    [Description(
        "Uses the Unity UI system. The prefab is on screen while there are Toasts to show, " +
        "and its Toasts UI component makes a copy of its Toast prefab for each one"
    )]
    [Image(typeof(IconUnityUI), ColorTheme.Type.TextLight)]

    [Serializable]
    public class ToastSkinUnityUI : ToastSkinBase, IAudit
    {
        private const int POOL_SIZE = 1;

        private const string ERR_NO_PREFAB = "Requires a prefab reference";
        private const string ERR_NO_TOASTS_UI = "The prefab requires a Toasts UI component";
        private const string ERR_NO_CONTAINER = "The Toasts UI component requires a Container";
        private const string ERR_NO_TOAST_UI = "The Toasts UI component requires a Toast prefab with a Toast UI component";

        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GameObject m_Prefab;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public override IToastsView Bind(ToastSkin skin)
        {
            string error = GetPrefabError(this.m_Prefab);

            if (error != null)
            {
                Debug.LogError(error, skin);
                return null;
            }

            GameObject instance = PoolManager.Pick(this.m_Prefab, POOL_SIZE);

            ToastsUI toastsUI = GetToastsUI(instance);
            toastsUI.Instance = instance;

            return toastsUI;
        }

        public override void Unbind(IToastsView view)
        {
            if (view is not ToastsUI toastsUI || toastsUI == null) return;
            if (toastsUI.isActiveAndEnabled) toastsUI.Instance.SetActive(false);
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private static string GetPrefabError(GameObject prefab)
        {
            if (prefab == null) return ERR_NO_PREFAB;

            ToastsUI toastsUI = GetToastsUI(prefab);
            if (toastsUI == null) return ERR_NO_TOASTS_UI;

            if (!toastsUI.HasContainer) return ERR_NO_CONTAINER;

            return toastsUI.HasToastPrefab
                ? null
                : ERR_NO_TOAST_UI;
        }

        private static ToastsUI GetToastsUI(GameObject instance)
        {
            return instance.GetComponentInChildren<ToastsUI>(true);
        }

        // AUDIT INTERFACE: -----------------------------------------------------------------------

        void IAudit.Audit(AuditReport report)
        {
            string error = GetPrefabError(this.m_Prefab);
            if (error != null) report.Error(error);
        }
    }
}
