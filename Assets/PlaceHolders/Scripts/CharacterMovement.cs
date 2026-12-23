using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CharacterMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] protected float _walkSpeed = 5f;
    [SerializeField] protected float _runSpeed = 8f;
    [SerializeField] private float _acceleration = 10f;
    [SerializeField] private float _turnSpeed = 10f;
    [SerializeField] private bool _controlRotation = true;
    public float BackwardModifier = 0;
    private bool _runButtonHeld;
    private bool _canSprintFromHold;

    [Header("Stair")]
    [SerializeField] private float _stairHeight;
    [SerializeField] private float _stairCheckOffset = 0.05f;
    [SerializeField] private float _stairCheckDistance = 0.3f;
    [SerializeField] private LayerMask _stairLayer;
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private float _stepTime = 0.5f;
    private bool _stairUp;
    public bool OnStair;
    private float _stepStartTime;
    private float _stepEndTime;
    private Vector3 _stepStart;
    private Vector3 _stepEnd;

    [Header("Airborne")]
    [SerializeField] private float _gravity = -20f;
    [SerializeField] private float _jumpHeight = 2.25f;
    [SerializeField] private float _airControl = 0.1f;
    [SerializeField] private bool _airTurning = true;
    [SerializeField] private int _maxJumpStage = 2;
    private int _jumpStage = 0;

    [Header("Grounding")]
    [SerializeField] private float _groundCheckOffset = 0.1f;
    [SerializeField] private float _groundCheckDistance = 0.4f;
    [SerializeField] private float _maxSlopeAngle = 40f;
    [SerializeField] private float _groundFudgeTime = 0.25f;
    [SerializeField] private LayerMask _groundMask = 1 << 0;
    [SerializeField] private Transform _stairDetectingPos;
    [SerializeField] private Transform _slopeDetectingPos;
    [SerializeField] private Transform _stairLimitingPos;
    [SerializeField] private float _stepHeight = 0.3f;
    [SerializeField] private float _stepSmooth = 0.1f;
    [SerializeField] private float _groundCheckToleranceOffset = 0.1f;
    [SerializeField] private Vector3 _wallCheck;
    [SerializeField] private float _slipSpeed = 8f;

    // think about preserving horizontal acceleartion while dashing
    [Header("Dash")]
    [SerializeField] private float _dashForce = 1f;
    [SerializeField] private float _dashTime = 0.5f;
    [SerializeField] private float _dashSmoothShift = 0.6f;
    [SerializeField] private float _dashDodgingInputMod = 0.2f;
    private float _dashTimer = 0f;
    private float _invulnerabilityTimer = 0f;
    private Vector3 _dashDirection;
    public bool IsDashing => _dashTimer > 0f;
    public bool IsInvulnerable => _invulnerabilityTimer > 0f;

    [Header("Stamina")]
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _runDrain = 15f;
    [SerializeField] private float _dashCost = 20f;
    [SerializeField] private float _staminaRegen = 25f;
    [SerializeField] private float _regenDelay = 1f;
    private float _currentStamina;
    private float _regenTimer;
    public float StaminaPercentage => _currentStamina / _maxStamina;

    /*
    [Header("Dodge")]
    [SerializeField] private float _dodgeForce = 100f;
    [SerializeField] private float _dodgeTime = 20f;
    [SerializeField] private float _realDashOffset = 7f;
    private float _dodgeTimer = 0f;
    */

    [Header("Navigation")]




    [HideInInspector]
    private bool _IsRolling = false;
    private RaycastHit rc;
    public bool IsStepping { get; set; }

    public float MoveSpeedMultiplier = 1f;
    public float Speed => _walkSpeed;
    public bool IsFudgeGrounded => Time.timeSinceLevelLoad < _lastGroundedTime + _groundFudgeTime;
    public Vector3 Velocity { get => _rigidbody.linearVelocity; protected set => _rigidbody.linearVelocity = value; }
    public Vector3 MoveInput;
    public Vector3 LocalMoveInput;
    public Vector3 LookDirection;
    public bool HasMoveInput;
    public bool IsGrounded;
    public Vector3 SurfaceVelocity;
    public bool CanMove = true;
    public Vector3 GroundNormal = Vector3.up;
    private float _lastGroundedTime;

    public float TurnSpeedMultiplier { get; set; } = 1f;
    public Vector3 GroundPoint;
    private Vector3 _groundCheckStart => transform.position + transform.up * _groundCheckOffset;

    protected bool _isRun;
    private Rigidbody _rigidbody;
    private CharacterAnimations _characterAnimations;
    private NavMeshAgent _navMeshAgent;

    // Start is called before the first frame update
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _characterAnimations = GetComponent<CharacterAnimations>();
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.useGravity = false;
        LookDirection = transform.forward;

        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updatePosition = false;
        _navMeshAgent.updateRotation = false;

        _currentStamina = _maxStamina;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position, transform.forward);
    }


    public void SetMoveInput(Vector3 input)
    {
        if (!CanMove)
        {
            MoveInput = Vector3.zero;
            return;
        }
        input = Vector3.ClampMagnitude(input, 1f);
        HasMoveInput = input.magnitude > 0.1f;
        input = HasMoveInput ? input : Vector3.zero;
        Vector3 flattened = new Vector3(input.x, 0f, input.z);
        flattened = flattened.normalized * input.magnitude;
        MoveInput = flattened;
        LocalMoveInput = transform.InverseTransformDirection(MoveInput);
    }

    // replaced toggle run 
    /*
    public void ToggleRun()
    {
        _isRun = !_isRun;
    }
    */

    public void PressDashRun()
    {
        if (_runButtonHeld) return;

        _runButtonHeld = true;
        _isRun = false;
        Dash();

        // Only allow sprinting after a successful dash.
        _canSprintFromHold = IsDashing;
    }

    public void ReleaseDashRun()
    {
        _runButtonHeld = false;
        _canSprintFromHold = false;
        _isRun = false;
    }

    public virtual void SetLookDirection(Vector3 direction)
    {
        if (!CanMove) return;
        if (direction.magnitude < 0.1f) return;
        LookDirection = new Vector3(direction.x, 0f, direction.z).normalized;
    }

    public void Jump()
    {
        if (!CanMove || _jumpStage >= _maxJumpStage) return;
        if (_jumpStage == 0 && !IsFudgeGrounded) return;

        float jumpVelocity = Mathf.Sqrt(2f * -_gravity * _jumpHeight);
        Velocity = new Vector3(Velocity.x, jumpVelocity, Velocity.z);
        _jumpStage++;
    }

    public void Dash()
    {   
        if(currentStamina < _dashCost) return;
        if (_dashTimer > 0f || _dashTime <= 0f) return;

        if (MoveInput.magnitude > 0.1f)
        {
            //dash in direction of movement input
            _dashDirection = MoveInput.normalized;
        }
        else
        {
            // if no input dash in the look direction
            _dashDirection = LookDirection.sqrMagnitude > 0.01f ? LookDirection.normalized : transform.forward;
        }
        _dashTimer = _dashTime;
        _invulnerabilityTimer = _dashTime;
        _currentStamina -= _dashCost;
    }

    public void DodgeBack()
    {
        Dash();
    }

    public bool CheckSlopeStep(Vector3 targetFacing)
    {
        if (Physics.Raycast(_stairDetectingPos.transform.position, targetFacing, out rc, 0.05f, _groundMask))
        {
            if (Vector3.Cross(rc.normal, Vector3.up).magnitude > 0.8f ||
            (!Physics.Raycast(_stairLimitingPos.transform.position, targetFacing, out rc, 0.06f, _groundMask)))
            {
                //_rigidbody.position += _stepSmooth * Vector3.up;
                return true;
            }
        }
        if (Physics.Raycast(_slopeDetectingPos.transform.position, targetFacing, out rc, 0.2f, _groundMask)) return true;
        return false;
    }

    private bool stepClimb()
    {

        bool step = CheckSlopeStep(transform.TransformDirection(Vector3.forward)) || CheckSlopeStep(transform.TransformDirection(1.5f, 0, 1)) || CheckSlopeStep(transform.TransformDirection(-1.5f, 0, 1));
        if (step) _rigidbody.position += _stepSmooth * Vector3.up * Mathf.Clamp01(MoveInput.magnitude * 10);
        return step;

        //RaycastHit hitLower;
        //if (Physics.Raycast(_stairDetectingPos.transform.position, transform.TransformDirection(Vector3.forward), out hitLower, 0.08f, _groundMask))
        //{
        //    RaycastHit hitUppder;
        //    if (!Physics.Raycast(_stairLimitingPos.transform.position, transform.TransformDirection(Vector3.forward), out hitUppder, 0.09f, _groundMask))
        //    {
        //        _rigidbody.position += _stepSmooth * Vector3.up;
        //        return true;
        //    }
        //}

        //RaycastHit hitLower45;
        //if (Physics.Raycast(_stairDetectingPos.transform.position, transform.TransformDirection(1.5f, 0, 1), out hitLower45, 0.08f, _groundMask))
        //{
        //    RaycastHit hitUppder45;
        //    if (!Physics.Raycast(_stairLimitingPos.transform.position, transform.TransformDirection(1.5f, 0, 1), out hitUppder45, 0.09f, _groundMask))
        //    {
        //        _rigidbody.position += _stepSmooth * Vector3.up;
        //        return true;
        //    }
        //}

        //RaycastHit hitLowerm45;
        //if (Physics.Raycast(_stairDetectingPos.transform.position, transform.TransformDirection(-1.5f, 0, 1), out hitLowerm45, 0.08f, _groundMask))
        //{
        //    RaycastHit hitUppderm45;
        //    if (!Physics.Raycast(_stairLimitingPos.transform.position, transform.TransformDirection(-1.5f, 0, 1), out hitUppderm45, 0.09f, _groundMask))
        //    {
        //        _rigidbody.position += _stepSmooth * Vector3.up;
        //        return true;
        //    }
        //}
        //return false;
    }

    public void SetCanMove(bool canMove)
    {
        CanMove = canMove;
    }


    protected virtual Vector3 VelocityCalc()
    {
        Vector3 input = MoveInput;
        Vector3 right = Vector3.Cross(transform.up, input);
        Vector3 forward = Vector3.Cross(right, GroundNormal);
        float spd = _isRun ? _runSpeed : _walkSpeed;

        Vector3 targetVelocity = forward * (spd * MoveSpeedMultiplier);
        if (!CanMove) targetVelocity = Vector3.zero;
        // adds velocity of surface under character, if character is stationary
        targetVelocity += SurfaceVelocity * (1f - Mathf.Abs(MoveInput.magnitude));
        return targetVelocity;
    }

    public virtual void FixedUpdate()
    {
        // Determine whether the player is running
        _isRun = !IsDashing && _runButtonHeld && _canSprintFromHold && HasMoveInput
            && _currentStamina > 0f;

        // Consume stamina if running
        if (_isRun)
        {
            _currentStamina -= _runDrain * Time.fixedDeltaTime;
            _currentStamina = Mathf.Max(0f, _currentStamina);

            _regenTimer = _regenDelay;

            // Stop sprinting when stamina runs out.
            if (_currentStamina <= 0f)
            {
                _isRun = false;
                _canSprintFromHold = false;
            }
        }
        else if (!IsDashing)
        {
            // Regenerate stamina after the delay.
            if (_regenTimer > 0f)
            {
                _regenTimer = Mathf.Max(0f, _regenTimer - Time.fixedDeltaTime);
            }
            else
            {
                _currentStamina += _staminaRegen * Time.fixedDeltaTime;
                _currentStamina = Mathf.Min(_currentStamina, _maxStamina);
            }
        }
        
        //No stairs yet
        //if(!OnStair) 
        //IsStepping = stepClimb();
        
        Vector3 targetVelocity = VelocityCalc();
        float backward = BackwardModifier * -2f + 1f;
        targetVelocity *= backward;
        // calculates acceleration required to reach desired velocity and applies air control if not grounded
        Vector3 velocityDiff = targetVelocity - Velocity;
        velocityDiff.y = 0f;
        float control = IsGrounded ? 1f : _airControl;
        Vector3 acceleration = velocityDiff * (_acceleration * control);
        // zeros acceleration if airborne and not trying to move (allows for nice jumping arcs)
        if (!IsGrounded && !HasMoveInput) acceleration = Vector3.zero;
        // add gravity
        acceleration += GroundNormal * _gravity;
        if (IsDashing)
        {
            float progress = 1f - (_dashTimer / _dashTime);
            float forceModifier = Mathf.Sin(progress * Mathf.PI) + 0.5f;

            Vector3 gravity = GroundNormal * _gravity;
            _rigidbody.AddForce(new Vector3(0f, gravity.y, 0f));

            _rigidbody.AddForce(
                _dashDirection * _dashForce * forceModifier,
                ForceMode.Force
            );

            _dashTimer = Mathf.Max(
                0f,
                _dashTimer - Time.fixedDeltaTime
            );
        }
        else
        {
            _rigidbody.AddForce(acceleration);
        }

        if (_invulnerabilityTimer > 0f)
        {
            _invulnerabilityTimer = Mathf.Max(0f, _invulnerabilityTimer - Time.fixedDeltaTime);
        }

        //reset double jump
        if (IsGrounded && Velocity.y <= 0f) _jumpStage = 0;

        /*
        if (_dodgeTimer > 0)
        {
            LookDirection = LookDirection * 0.05f + transform.forward * 0.95f;

            if (_dodgeTimer < _dodgeTime - _realDashOffset)
            {
                _rigidbody.AddForce(-transform.forward * _dodgeForce);
            }
            _dodgeTimer--;
            //acceleration *= _dashDodgingInputMod;
            //mix lookdirection with forward transform
        }
        */

        // rotates character towards movement direction
        if (_controlRotation && (IsGrounded || _airTurning))
        {
            Vector3 forwardLocal = transform.forward;
            float turnDirection = -Mathf.Sign(Vector3.Cross(LookDirection, forwardLocal).y);
            float turnMagnitude = 1f - Mathf.Clamp01(Vector3.Dot(forwardLocal, LookDirection));
            float angularVelocity = turnMagnitude * _turnSpeed * TurnSpeedMultiplier * turnDirection;
            _rigidbody.angularVelocity = new Vector3(0f, angularVelocity, 0f);
        }

    }


    // Update is called once per frame
    public virtual void Update()
    {
        bool b = CheckGrounded();
        IsGrounded = IsStepping ? true : b;

        if (_navMeshAgent.hasPath)
        {
            Vector3 nextPathPoint = _navMeshAgent.path.corners[1];
            Vector3 pathDir = (nextPathPoint - transform.position).normalized;
            SetMoveInput(pathDir);
            SetLookDirection(pathDir);

        }

        _navMeshAgent.nextPosition = transform.position;
    }

    public void LightImpact()
    {
        _characterAnimations.SetAnimatorTrigger("LightImpact");
    }

    public void AttackBlockedImpact()
    {
        _characterAnimations.SetAnimatorTrigger("AttackBlockedImpact");

    }

    private bool CheckGrounded()
    {
        Vector3 gCLeft = _groundCheckStart;
        gCLeft -= _groundCheckToleranceOffset * transform.right;
        Vector3 gCRight = _groundCheckStart;
        gCRight += _groundCheckToleranceOffset * transform.right;
        Vector3 gCForward = _groundCheckStart;
        gCRight += _groundCheckToleranceOffset * transform.forward;
        // raycast to find ground
        bool hit1 = Physics.Raycast(gCLeft, -transform.up, out RaycastHit hitInfo, _groundCheckDistance, _groundMask);
        bool hit2 = Physics.Raycast(gCRight, -transform.up, out RaycastHit hitInfo2, _groundCheckDistance, _groundMask);
        bool hit3 = Physics.Raycast(gCForward, -transform.up, out RaycastHit hitInfo3, _groundCheckDistance, _groundMask);
        bool hit = hit1 || hit2 || hit3;


        GroundNormal = Vector3.up;
        SurfaceVelocity = Vector3.zero;

        // if ground wasn't hit, character is not grounded
        if (!hit)
        {
            if (_rigidbody.linearVelocity.magnitude < 0.05f) SlipCheck();
            return false;
        }

        // gets velocity of surface underneath character if applicable
        if (hitInfo.rigidbody != null || hitInfo2.rigidbody != null || hitInfo3.rigidbody != null) SurfaceVelocity = hitInfo.rigidbody.linearVelocity;

        //stores ground point
        GroundPoint = hitInfo.point;
        // test angle between character up and ground, angles above _maxSlopeAngle are invalid
        bool angleValid = Vector3.Angle(transform.up, hitInfo.normal) < _maxSlopeAngle;
        if (angleValid)
        {
            // record last time character was grounded and set correct floor normal direction
            _lastGroundedTime = Time.timeSinceLevelLoad;
            GroundNormal = hitInfo.normal;
            return true;
        }

        return false;
    }
    public void InterpolateRigidBody() => _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;

    private void SlipCheck()
    {
        RaycastHit hitInfo;
        Vector3 raySpawnPos = transform.position + Vector3.up * _wallCheck.y;

        Vector3 forward = transform.forward * _wallCheck.x;
        Vector3 back = -transform.forward * _wallCheck.x;
        Vector3 right = transform.right * _wallCheck.x;
        Vector3 left = -transform.right * _wallCheck.x;

        Ray frontRay = new Ray(raySpawnPos, forward);
        Ray backRay = new Ray(raySpawnPos, back);
        Ray rightRay = new Ray(raySpawnPos, right);
        Ray leftRay = new Ray(raySpawnPos, left);

        float dis = _wallCheck.x;

        bool hit = false;
        if (Physics.Raycast(frontRay, out hitInfo, dis, _groundMask))
        {
            HitForSlip(transform.forward);
            hit = true;
        }
        if (Physics.Raycast(backRay, out hitInfo, dis, _groundMask) || Physics.Raycast(rightRay, out hitInfo, dis, _groundMask) || Physics.Raycast(leftRay, out hitInfo, dis, _groundMask))
        {
            HitForSlip(hitInfo.normal);
            hit = true;
        }
    }

    private void HitForSlip(Vector3 dir)
    {
        _rigidbody.AddForce(((dir * _slipSpeed) + Vector3.down) * Time.deltaTime);
    }

    public void MoveTo(Vector3 destination)
    {
        BackwardModifier = 0f;
        _navMeshAgent.SetDestination(destination);
    }

    public void MoveAwayFrom(Vector3 awayTarget, float speedRatio)
    {
        _navMeshAgent.SetDestination(awayTarget);
        BackwardModifier = 1;
        MoveSpeedMultiplier = speedRatio;
    }

    public void ResetBackwardModifier()
    {
        BackwardModifier = 0f;
    }

    public void Stop()
    {
        _navMeshAgent.ResetPath();
        BackwardModifier = 0;
        MoveSpeedMultiplier = 1;
        SetMoveInput(Vector3.zero);
    }
}
