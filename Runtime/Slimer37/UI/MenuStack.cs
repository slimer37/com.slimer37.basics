using System.Collections.Generic;
using UnityEngine;

namespace Slimer37.UI
{
    public class MenuStack
    {
        public static MenuStack Global { get; private set; }

        public int OpenMenuCount => _openMenus.Count;

        private readonly List<ICloseable> _openMenus = new();

        public void Push(ICloseable menu)
        {
            _openMenus.Add(menu);
        }

        public ICloseable CloseTop()
        {
            if (OpenMenuCount == 0) return null;

            ICloseable top = _openMenus[^1];
            top.Close();

            return top;
        }

        public void Closed(ICloseable menu)
        {
            _openMenus.Remove(menu);
        }

        public void Clear()
        {
            _openMenus.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Setup()
        {
            Global = new MenuStack();
        }
    }

    public interface ICloseable
    {
        void Close();
    }
}