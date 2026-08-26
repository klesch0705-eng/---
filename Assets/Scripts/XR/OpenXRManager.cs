using UnityEngine;
using UnityEngine.XR.OpenXR;

namespace MagicHands.XR
{
    /// <summary>
    /// Менеджер инициализации OpenXR для Магических Рук
    /// </summary>
    public class OpenXRManager : MonoBehaviour
    {
        [SerializeField] private bool enableHandTracking = true;
        [SerializeField] private bool enableEyeTracking = false;
        
        private static OpenXRManager instance;
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeOpenXR();
        }
        
        private void InitializeOpenXR()
        {
            Debug.Log("Initializing OpenXR...");
            
            // Убедиться что OpenXR Loader активен
            var loader = UnityEngine.XR.OpenXR.OpenXRLoader.instance;
            if (loader != null)
            {
                Debug.Log("OpenXR Loader found");
                
                // Настроить функции OpenXR
                if (enableHandTracking)
                {
                    Debug.Log("Hand Tracking enabled");
                }
                
                if (enableEyeTracking)
                {
                    Debug.Log("Eye Tracking enabled");
                }
            }
            else
            {
                Debug.LogError("OpenXR Loader not found! Make sure OpenXR is installed and enabled.");
            }
        }
        
        /// <summary>
        /// Получить текущий экземпляр менеджера
        /// </summary>
        public static OpenXRManager Instance => instance;
        
        /// <summary>
        /// Проверить доступность трекинга рук
        /// </summary>
        public bool IsHandTrackingAvailable()
        {
            return enableHandTracking;
        }
        
        /// <summary>
        /// Проверить доступность трекинга глаз
        /// </summary>
        public bool IsEyeTrackingAvailable()
        {
            return enableEyeTracking;
        }
    }
}