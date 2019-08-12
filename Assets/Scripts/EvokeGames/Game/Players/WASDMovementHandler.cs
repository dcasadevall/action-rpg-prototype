using Sirenix.OdinInspector;
using UnityEngine;

namespace EvokeGames.Game.Players {
    /// <summary>
    /// Prototype script to control a character using WASD.
    /// Movement is relative to the main camera.
    /// </summary>
    public class WASDMovementHandler : MonoBehaviour {
        private const float kMovementSpeed = 5.0f;

        [SerializeField]
        [Required]
        private CharacterController _characterController;
        
        private void Update() {
            float horizontalValue = Input.GetAxis("Horizontal");
            float verticalValue = Input.GetAxis("Vertical");
            
            Vector3 forward = Camera.main.transform.forward;
            forward. y = 0;
            forward = Vector3.Normalize(forward);
            Vector3 right = Quaternion.Euler(new Vector3(0,90,0)) * forward;

            float deltaX = horizontalValue * kMovementSpeed;
            float deltaZ = verticalValue * kMovementSpeed;
            Vector3 horizontalMovement = right * deltaX;
            Vector3 verticalMovement = forward * deltaZ;
            Vector3 targetDirection = horizontalMovement + verticalMovement;

            Vector3 rotateDirection = Vector3.RotateTowards(transform.forward, targetDirection, 99.0f, 0.0F);
            transform.rotation = Quaternion.LookRotation(rotateDirection);
            _characterController.SimpleMove(targetDirection);
        }
    }
}