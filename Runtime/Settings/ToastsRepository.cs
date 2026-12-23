using System;
using UnityEngine;

namespace VisualScript.Runtime.Toasts
{
    [Serializable] [Repository(ID)]
    public class ToastsRepository : TRepository<ToastsRepository>
    {
        private const string ID = "vs.toasts";

        // REPOSITORY PROPERTIES: -----------------------------------------------------------------

        public override string Id => ID;

        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private ToastSkin m_DefaultSkin;

        // PROPERTIES: ----------------------------------------------------------------------------

        public ToastSkin DefaultSkin => this.m_DefaultSkin;
    }
}
