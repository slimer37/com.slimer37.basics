using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Slimer37.UI
{
    [AutoStaticsCleanup]
    public static partial class PersistentMenuUtility
    {
        private static GameObject s_menuObjectParent;

        private static readonly Dictionary<Type, Component> s_menus = new();

        private static void CreateParentIfDoesntExist()
        {
            if (s_menuObjectParent) return;

            s_menuObjectParent = new GameObject("Persistent Menus")
            {
                hideFlags = HideFlags.NotEditable
            };

            Object.DontDestroyOnLoad(s_menuObjectParent);
        }

        public static TMenu FindPersistentMenu<TMenu>() where TMenu : Component
        {
            return s_menus.TryGetValue(typeof(TMenu), out Component c) ? (TMenu)c : null;
        }

        public static TMenu CreatePersistentMenuObject<TMenu>(string name, IPanelRendererSettings settings,
            params Type[] additionalComponents) where TMenu : Component
        {
            return CreatePersistentMenuObject<TMenu>(name, settings.Document, settings.PanelSettings,
                settings.SortingOrder, additionalComponents);
        }

        public static TMenu CreatePersistentMenuObject<TMenu>(string name, VisualTreeAsset document,
            PanelSettings panelSettings, int sortingOrder = 0, params Type[] additionalComponents)
            where TMenu : Component
        {
            if (!document || !panelSettings)
            {
                throw new ArgumentException(
                    $"Menu \"{name}\" requires {nameof(document)} and {nameof(panelSettings)} to be assigned.");
            }

            CreateParentIfDoesntExist();

            GameObject hostObject = new(name)
            {
                hideFlags = HideFlags.NotEditable
            };

            hostObject.transform.SetParent(s_menuObjectParent.transform);

            PanelRenderer renderer = hostObject.AddComponent<PanelRenderer>();

            renderer.visualTreeAsset = document;
            renderer.sortingOrder = sortingOrder;
            renderer.panelSettings = panelSettings;

            TMenu component = hostObject.AddComponent<TMenu>();

            s_menus.Add(typeof(TMenu), component);

            foreach (Type additionalComponent in additionalComponents)
            {
                hostObject.AddComponent(additionalComponent);
            }

            return component;
        }
    }

    public interface IPanelRendererSettings
    {
        public VisualTreeAsset Document { get; }
        public int SortingOrder { get; }
        public PanelSettings PanelSettings { get; }
    }
}