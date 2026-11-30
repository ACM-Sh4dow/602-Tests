using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementStrategy : MonoBehaviour, TestMovementStrategy
{
    private float movementSpeed = .1f;
    private float fallSpeed = .1f;
    private Rigidbody rb;
    private CapsuleCollider playerCollider;
    private LayerMask collisionLayers;

    private Vector3 walkInput;
    
    public const int MaxDepth = 3;
    private const float FloatingPointErrorCheck = 0.001f;
    private const float LeewayFraction = 0.95f;
    private const float MaxSlopeAngle = 45.001f;
    
    private bool jumping = false;
    private const float JumpSpeed = 0.2f;
    private const float JumpTime = .25f;
    private float jumpStartTime = 0f;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<CapsuleCollider>();
        collisionLayers = LayerMask.GetMask("Environment");
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (GroundCheck(playerCollider, collisionLayers) == null || jumping)
        {
            return;
        }
        
        jumping = true;    
    }

    public void Walk(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>().normalized;
        if (!context.canceled)
        {
            walkInput = new Vector3(input.x, 0, input.y);
        }
        else
        {
            walkInput = Vector3.zero;
        }
    }

    private void FixedUpdate()
    {
        Vector3 moveDirection = Quaternion.Euler(0, transform.eulerAngles.y, 0) * walkInput;
        
        Vector3 walkVelocity = CollideAndSlide(
            playerCollider,
            collisionLayers,
            moveDirection * movementSpeed, 
            transform.position, 
            moveDirection, 
            0);

        Vector3 fallVelocity = Vector3.zero;
        Vector3 jumpVelocity = Vector3.zero;
        
        if (GroundCheck(playerCollider, collisionLayers) == null)
        {
            fallVelocity = CollideAndSlide(
                playerCollider,
                collisionLayers,
                Vector3.down * fallSpeed,
                transform.position,
                Vector3.down,
                0);
        }
        
        if (jumping)
        {
            if (jumpStartTime == 0f)
            {
                jumpStartTime = Time.time;
            }
            else if (jumpStartTime + JumpTime < Time.time)
            {
                jumpStartTime = 0f;
                jumping = false;
            }
            else
            {
                jumpVelocity = CollideAndSlide(
                    playerCollider,
                    collisionLayers,
                    Vector3.up * JumpSpeed,
                    transform.position,
                    Vector3.up,
                    0);
            }
        }
        
        rb.MovePosition(transform.position + walkVelocity + fallVelocity + jumpVelocity);
    }
    
    private Vector3 CollideAndSlide(CapsuleCollider collider, LayerMask collisionLayers, Vector3 velocity, Vector3 position, Vector3 targetDirection, int depth)
    {
        #region Base Case

        if (depth >= MaxDepth)
        {
            return Vector3.zero;
        }

        #endregion
        
        float distance = velocity.magnitude;

        #region FloatingPointErrorCheck
        if (distance < FloatingPointErrorCheck)
        {
            return Vector3.zero;
        }
        #endregion
        #region GetColliderInfo

        var capsuleRadius = collider.radius;
        var capsuleHeight = collider.height;
        var capsulePointFromCenter = (capsuleHeight / 2) - capsuleRadius;

        #endregion
        #region Logic
        
        #region CreateCapsuleCastParameters
        RaycastHit hit;

        Vector3 point1 = new Vector3(position.x, position.y + capsulePointFromCenter, position.z);
        Vector3 point2 = new Vector3(position.x, position.y - capsulePointFromCenter, position.z);
        #endregion

        if (Physics.CapsuleCast(
                point1,
                point2,
                capsuleRadius * LeewayFraction,
                velocity.normalized,
                out hit,
                distance,
                collisionLayers,
                QueryTriggerInteraction.Ignore))
        {
            
            Vector3 snapToSurface = velocity.normalized * Mathf.Max(0, hit.distance - FloatingPointErrorCheck);

            Vector3 remainder = velocity - snapToSurface;
            float angle = Vector3.Angle(Vector3.up, hit.normal);
            
            float scale;

            if (angle <= MaxSlopeAngle)
            {
                scale = 1;
            }
            else
            {
                scale = 1 - Vector3.Dot(
                    new Vector3(hit.normal.x, 0, hit.normal.z).normalized,
                    -new Vector3(targetDirection.x, 0, targetDirection.z).normalized);
            }

            remainder = Vector3.ProjectOnPlane(remainder, hit.normal) * scale;

            return snapToSurface + CollideAndSlide(
                collider,
                collisionLayers,
                remainder,
                position + snapToSurface,
                targetDirection,
                depth + 1);
        }

        #endregion
        #region Default Case

        return velocity;

        #endregion
    }
    
    public static RaycastHit? GroundCheck(CapsuleCollider collider, LayerMask groundLayer)
    {
        #region Variables
        Vector3 capsuleCenter = collider.transform.TransformPoint(collider.center);
        float worldRadius = collider.radius * Mathf.Max(
            collider.transform.lossyScale.x, 
            collider.transform.lossyScale.z);
        float castLift = worldRadius; 
        float skinWidth = 0.01f;
        
        Vector3 origin = capsuleCenter - Vector3.up * ((collider.height / 2f - collider.radius) * collider.transform.lossyScale.y - castLift);
        float castDistance = castLift + skinWidth;
        #endregion
        
        #region Hit
        if (Physics.SphereCast(
                origin,
                worldRadius,
                Vector3.down,
                out RaycastHit hit,
                castDistance,
                groundLayer,
                QueryTriggerInteraction.Ignore))
        {
            return hit;
        }
        #endregion
        #region Miss
        return null;
        #endregion
    }
}
