using System;
using UnityEngine;

namespace VisualScript.Runtime.Toasts
{
    [Serializable]
    public class ToastData
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetString m_Title = new GetString("My Toast");
        [SerializeField] private GetString m_Description = new GetString();
        [SerializeField] private GetSprite m_Icon = new GetSprite();
        [SerializeField] private GetColor m_Color = new GetColor(Color.white);
        [SerializeField] private GetInteger m_Amount = new GetInteger(1);
        [SerializeField] private GetAudioResource m_Audio = new GetAudioResource();

        [SerializeField] private TimeScale m_TimeScale = new TimeScale(
            TimeSource.GameTime,
            TypeGameObjectSource.Create()
        );

        [SerializeField] private GetNumber m_Duration = new GetNumber(3f);
        [SerializeField] private EnablerSignalGetNumber m_Group = new EnablerSignalGetNumber(false, 0.5f);

        [SerializeField] private GetScriptableObject m_Skin = new GetScriptableObject(
            new TypeScriptableObjectToastsDefaultSkin()
        );

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public ToastConfig Get(Args args)
        {
            ToastConfig config = new ToastConfig(
                this.m_Skin.Get<ToastSkin>(args),
                this.m_Title.Get(args),
                this.m_Description.Get(args),
                this.m_Icon.Get(args),
                this.m_Color.Get(args),
                this.m_Amount.GetInt(args),
                this.m_Audio.Get(args),
                this.m_TimeScale.GetTimeScale(args),
                this.m_Duration.GetFloat(args)
            );

            return this.m_Group.IsEnabled
                ? config.WithGroup(this.m_Group.GetFloat(args))
                : config;
        }

        // STRING: --------------------------------------------------------------------------------

        public override string ToString() => this.m_Title.ToString();
    }
}
