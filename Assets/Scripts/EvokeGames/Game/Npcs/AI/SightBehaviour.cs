using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvokeGames.Game.Npcs.AI {
    public class SightBehaviour : MonoBehaviour, ISightSense {
        private const float kSightRadius = 100.0f;
        private const float kSightHeight = 0.5f;
        private const int kNumRaycasts = 30;
        private const float kSightDistance = 10.0f;

        public event EventHandler<SenseEventArgs> CharactersSighted = delegate {};
        public event EventHandler<SenseEventArgs> CharactersNoLongerSighted = delegate {};

        public LayerMask sensedLayer;

        public IEnumerable<Transform> SightedCharacters {
            get {
                for (int i = 0; i < kNumRaycasts; i++) {
                    if (_charactersSeen[i] == null) {
                        continue;
                    }

                    yield return _charactersSeen[i];
                }
            }
        }

        private readonly Vector3[] _sightEndPoints = new Vector3[kNumRaycasts];
        private readonly Transform[] _charactersSeen = new Transform[kNumRaycasts];
        
        private void Update() {
            for (int i = 0; i < kNumRaycasts; i++) {
                Transform previouslySightedTransform = _charactersSeen[i];
                _charactersSeen[i] = null;
                const float step = (1.0f / kNumRaycasts) * kSightRadius;
                float angle = -kSightRadius / 2.0f + step * i;
                Ray ray = new Ray(transform.position + Vector3.up * kSightHeight, Quaternion.AngleAxis(angle, Vector3.up) * transform.forward);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, kSightDistance)) {
                    _sightEndPoints[i] = hit.point;
                    if (sensedLayer == (sensedLayer | (1 << hit.collider.gameObject.layer))) {
                        _charactersSeen[i] = hit.transform;
                    }
                } else {
                    _sightEndPoints[i] = ray.origin + ray.direction * kSightDistance;
                }

                HandleNotifySightingDifferences(previouslySightedTransform, _charactersSeen[i]);
            }           
        }

        private void HandleNotifySightingDifferences(Transform previousTransform, Transform newTransform) {
            List<Transform> sightedTransforms = new List<Transform>();
            List<Transform> lostTransforms = new List<Transform>();
            if (previousTransform == null && newTransform != null) {
                sightedTransforms.Add(newTransform);
                SenseEventArgs eventArgs = new SenseEventArgs(sensedTransforms: sightedTransforms);
                CharactersSighted.Invoke(this, eventArgs);
                return;
            }

            // TODO: Have a way to "not forget" about a sighted player
            /* 
            if (newTransform == null && previousTransform != null) {
                lostTransforms.Add(previousTransform);
                return;
            }
            */

            if (newTransform != previousTransform) {
                lostTransforms.Add(previousTransform);
                sightedTransforms.Add(newTransform);
            }

            SenseEventArgs sightedEventArgs = new SenseEventArgs(sensedTransforms: sightedTransforms);
            CharactersSighted.Invoke(this, sightedEventArgs);
            
            SenseEventArgs lostEventArgs = new SenseEventArgs(sensedTransforms: lostTransforms);
            CharactersNoLongerSighted.Invoke(this, lostEventArgs);
        }

        private void OnDrawGizmos() {
            for (int i = 0; i < kNumRaycasts; i++) {
                if (_charactersSeen[i] != null) {
                    Gizmos.color = Color.red;
                } else {
                    Gizmos.color = Color.white;
                }
                
                Gizmos.DrawLine(transform.position + Vector3.up * kSightHeight, _sightEndPoints[i]);
            }
        }
    }
}