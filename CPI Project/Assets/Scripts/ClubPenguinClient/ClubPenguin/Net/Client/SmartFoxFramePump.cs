using UnityEngine;
using System;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Client
{
    [AutoStaticsCleanup]
    public partial class SmartFoxFramePump : MonoBehaviour
    {
        private static SmartFoxFramePump _instance;

        private Action _onTick;

        public static void Register(Action tickAction)
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("SmartFoxFramePump");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<SmartFoxFramePump>();
            }

            _instance._onTick = tickAction;
        }

        void Update()
        {
           _onTick?.Invoke();
        }
    }
}
