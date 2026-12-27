using UnityEngine;

namespace QuickSellFlea;

/// <summary>
/// <see cref="CSF_Plugin"/> is not a <see cref="MonoBehaviour"/> on IL2CPP and has no Update of its own
/// </summary>
internal sealed class CSF_Component(IntPtr pointer) : MonoBehaviour(pointer)
{
    private void Update()
    {
        CSF_Plugin.CheckChangeCurrencyKey();
    }
}
