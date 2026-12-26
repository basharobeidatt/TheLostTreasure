using UnityEngine;

public class MobileControlsVisibility : MonoBehaviour
{
    void Awake()
    {
        // إظهار أزرار اللمس فقط على الأندرويد/الآيفون أو الأجهزة التي تدعم اللمس
        bool isMobile = Application.isMobilePlatform || Input.touchSupported;

        // داخل محرر Unity على اللابتوب، نُخفيها تلقائياً إلا إذا شغّلت وضع محاكاة التلفون (Device Simulator)
#if UNITY_EDITOR
        isMobile = UnityEngine.Device.Application.isMobilePlatform;
#endif

        gameObject.SetActive(isMobile);
    }
}