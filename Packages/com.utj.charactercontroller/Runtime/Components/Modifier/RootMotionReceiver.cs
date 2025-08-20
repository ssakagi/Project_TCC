using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.TinyCharacterController.Modifier
{
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    public class RootMotionReceiver : MonoBehaviour
    {
        public Vector3 Velocity { get; private set; }
        public Quaternion Rotation { get; private set; }

        private Animator _animator;

        void Awake()
        {
            TryGetComponent(out _animator);
        }

        void OnAnimatorMove()
        {
            Velocity = _animator.velocity; // アニメーションクリップ自体にルートモーションとしてこれらを取り出すための情報が埋め込まれている必要がある
            // (つまりモーション製作者の仕事であってUnityが何か天才的なロジックで動きを推測しているわけではない)
            Rotation = _animator.deltaRotation;
        }
    }
}