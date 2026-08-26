using UnityEngine;
using UnityEngine.XR.Hands;
using UnityEngine.XR.OpenXR;

namespace MagicHands.Hand
{
    /// <summary>
    /// Отслеживает позицию и жесты рук с использованием OpenXR Hand Tracking
    /// </summary>
    public class OpenXRHandTracker : MonoBehaviour
    {
        [SerializeField] private XRHand hand = XRHand.Right;
        [SerializeField] private float gestureThreshold = 0.5f;
        
        private XRHandSubsystem handSubsystem;
        private Vector3 handPosition;
        private Quaternion handRotation;
        private bool isTracking;
        
        // Жесты рук
        public enum HandGesture
        {
            Open,      // Открытая ладонь
            Fist,      // Кулак
            Pinch,     // Щипок
            Point,     // Указание
            Thumbs,    // Большой палец вверх
            Unknown
        }
        
        private HandGesture currentGesture = HandGesture.Unknown;
        
        private void Start()
        {
            InitializeOpenXRHand();
        }
        
        private void InitializeOpenXRHand()
        {
            // Получить OpenXR Hand Subsystem
            var hands = UnityEngine.XR.OpenXR.Features.MockHands.MockHands.subsystemDescriptors;
            if (hands.Count > 0)
            {
                handSubsystem = hands[0].Create() as XRHandSubsystem;
                if (handSubsystem != null)
                {
                    handSubsystem.Start();
                    isTracking = true;
                    Debug.Log($"OpenXR Hand Tracker initialized for {hand}");
                }
            }
            else
            {
                Debug.LogWarning("OpenXR Hand Tracking not available");
                isTracking = false;
            }
        }
        
        private void Update()
        {
            if (!isTracking || handSubsystem == null) return;
            
            UpdateHandTracking();
            DetectGesture();
        }
        
        private void UpdateHandTracking()
        {
            // Обновить позицию и ориентацию руки из OpenXR
            if (handSubsystem.TryGetHandJoints(hand, out var joints))
            {
                // Получить позицию ладони (костяшка запястья)
                foreach (var joint in joints)
                {
                    if (joint.id == XRHandJointID.Palm)
                    {
                        handPosition = joint.pose.position;
                        handRotation = joint.pose.rotation;
                        break;
                    }
                }
            }
        }
        
        private void DetectGesture()
        {
            if (!handSubsystem.TryGetHandJoints(hand, out var joints))
                return;
            
            // Анализировать положение пальцев для обнаружения жестов
            float thumbCurl = CalculateFingerCurl(joints, XRHandFingerID.Thumb);
            float indexCurl = CalculateFingerCurl(joints, XRHandFingerID.Index);
            float middleCurl = CalculateFingerCurl(joints, XRHandFingerID.Middle);
            float ringCurl = CalculateFingerCurl(joints, XRHandFingerID.Ring);
            float pinkyCurl = CalculateFingerCurl(joints, XRHandFingerID.Pinky);
            
            // Определить жест по положению пальцев
            if (thumbCurl > gestureThreshold && indexCurl > gestureThreshold && 
                middleCurl > gestureThreshold && ringCurl > gestureThreshold && pinkyCurl > gestureThreshold)
            {
                currentGesture = HandGesture.Fist;
            }
            else if (thumbCurl < gestureThreshold && indexCurl < gestureThreshold && 
                     middleCurl < gestureThreshold && ringCurl < gestureThreshold && pinkyCurl < gestureThreshold)
            {
                currentGesture = HandGesture.Open;
            }
            else if (thumbCurl < gestureThreshold && indexCurl > gestureThreshold && pinkyCurl < gestureThreshold)
            {
                currentGesture = HandGesture.Point;
            }
            else if (thumbCurl > gestureThreshold && indexCurl > gestureThreshold && 
                     middleCurl < gestureThreshold)
            {
                currentGesture = HandGesture.Pinch;
            }
            else
            {
                currentGesture = HandGesture.Unknown;
            }
        }
        
        private float CalculateFingerCurl(NativeArray<XRHandJoint> joints, XRHandFingerID fingerId)
        {
            // Базовая реализация - расстояние между кончиком пальца и основанием
            XRHandJoint tipJoint = default;
            XRHandJoint baseJoint = default;
            
            foreach (var joint in joints)
            {
                if (joint.id == XRHandJointIDUtility.GetTipJointID(fingerId))
                    tipJoint = joint;
                if (joint.id == XRHandJointIDUtility.GetBaseJointID(fingerId))
                    baseJoint = joint;
            }
            
            if (tipJoint.id != XRHandJointID.Invalid && baseJoint.id != XRHandJointID.Invalid)
            {
                float distance = Vector3.Distance(tipJoint.pose.position, baseJoint.pose.position);
                return Mathf.Clamp01(distance);
            }
            
            return 0f;
        }
        
        /// <summary>
        /// Получить текущую позицию руки
        /// </summary>
        public Vector3 GetHandPosition() => handPosition;
        
        /// <summary>
        /// Получить текущий поворот руки
        /// </summary>
        public Quaternion GetHandRotation() => handRotation;
        
        /// <summary>
        /// Получить текущий жест руки
        /// </summary>
        public HandGesture GetCurrentGesture() => currentGesture;
        
        /// <summary>
        /// Проверить, отслеживается ли рука
        /// </summary>
        public bool IsTracking() => isTracking;
        
        private void OnDestroy()
        {
            if (handSubsystem != null && handSubsystem.running)
            {
                handSubsystem.Stop();
                handSubsystem.Dispose();
            }
        }
    }
}