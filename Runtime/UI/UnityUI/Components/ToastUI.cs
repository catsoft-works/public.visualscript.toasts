using System;
using UnityEngine;
using UnityEngine.UI;
using VisualScript.Runtime.UI;

namespace VisualScript.Runtime.Toasts
{
    [AddComponentMenu("Visual Script/UI/Toast UI")]
    [DisallowMultipleComponent]

    [Serializable]
    public class ToastUI : MonoBehaviour
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private TextUI m_Title = new TextUI();
        [SerializeField] private TextUI m_Description = new TextUI();
        [SerializeField] private Image m_Icon;
        [SerializeField] private Graphic m_Color;

        [SerializeField] private TextUI m_Amount = new TextUI();
        [SerializeField] private TextUI m_Count = new TextUI();

        [SerializeField] private Button m_ButtonDismiss;

        [SerializeField] private Image m_Duration;

        [SerializeField] private CanvasGroup m_Visibility;
        [SerializeField] private RectTransform m_Position;
        [SerializeField] private float m_Distance = 32f;
        [SerializeField] private EaseMode m_Easing = EaseMode.Out;

        [SerializeField] private GameObject m_ActiveIfTitle;
        [SerializeField] private GameObject m_ActiveIfDescription;
        [SerializeField] private GameObject m_ActiveIfIcon;
        [SerializeField] private GameObject m_ActiveIfGrouped;
        [SerializeField] private GameObject m_ActiveIfHiding;

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private ToastsUI m_ToastsUI;
        [NonSerialized] private Toast m_Toast;

        [NonSerialized] private int m_AmountShown = int.MinValue;
        [NonSerialized] private int m_CountShown = int.MinValue;

        [NonSerialized] private Vector2 m_RestPosition;

        // INITIALIZERS: --------------------------------------------------------------------------

        private void Awake()
        {
            if (this.m_Position != null) this.m_RestPosition = this.m_Position.anchoredPosition;
        }

        private void OnEnable()
        {
            if (this.m_ButtonDismiss != null) this.m_ButtonDismiss.onClick.AddListener(this.OnDismiss);
        }

        private void OnDisable()
        {
            if (this.m_ButtonDismiss != null) this.m_ButtonDismiss.onClick.RemoveListener(this.OnDismiss);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void Bind(ToastsUI toastsUI, Toast toast)
        {
            this.m_ToastsUI = toastsUI;
            this.m_Toast = toast;
        }

        public void Refresh(in ToastEntry entry)
        {
            this.m_Title.Text = entry.title;
            this.m_Description.Text = entry.description;

            if (this.m_Icon != null) this.m_Icon.sprite = entry.icon;
            if (this.m_Color != null) this.m_Color.color = entry.color;

            if (this.m_AmountShown != entry.amount)
            {
                this.m_AmountShown = entry.amount;
                this.m_Amount.Text = entry.amount.ToString();
            }

            if (this.m_CountShown != entry.count)
            {
                this.m_CountShown = entry.count;
                this.m_Count.Text = entry.count.ToString();
            }

            if (this.m_Duration != null) this.m_Duration.fillAmount = 1f - entry.progress;
            if (this.m_Visibility != null) this.m_Visibility.alpha = entry.visibility;

            if (this.m_Position != null)
            {
                float distance = this.m_Distance * (1f - Ease.Get(this.m_Easing, entry.visibility));
                this.m_Position.anchoredPosition = this.m_RestPosition - GetDirection(entry.direction) * distance;
            }

            SetActive(this.m_ActiveIfTitle, entry.HasTitle);
            SetActive(this.m_ActiveIfDescription, entry.HasDescription);
            SetActive(this.m_ActiveIfIcon, entry.HasIcon);
            SetActive(this.m_ActiveIfGrouped, entry.IsGrouped);
            SetActive(this.m_ActiveIfHiding, entry.isHiding);
        }

        // CALLBACK METHODS: ----------------------------------------------------------------------

        private void OnDismiss()
        {
            if (this.m_ToastsUI != null) this.m_ToastsUI.Director?.Dismiss(this.m_Toast);
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private static Vector2 GetDirection(ToastDirection direction) => direction switch
        {
            ToastDirection.Up => Vector2.up,
            ToastDirection.Right => Vector2.right,
            ToastDirection.Left => Vector2.left,
            ToastDirection.Down => Vector2.down,
            _ => Vector2.zero
        };

        private static void SetActive(GameObject target, bool isActive)
        {
            if (target != null && target.activeSelf != isActive) target.SetActive(isActive);
        }
    }
}
