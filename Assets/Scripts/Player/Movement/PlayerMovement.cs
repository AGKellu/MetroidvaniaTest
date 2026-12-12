//using System.Numerics;
//using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;
using System.Collections;
using System.Collections.Generic;
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Actions")]
    private InputAction moveActionRight;
    private InputAction moveActionLeft;
    //private InputAction moveActionCrouch;
    private InputAction Jump;
    private InputAction Slide;
    private InputAction CamToggle;
    private InputAction OpenMenu;

    //private InputAction OpenMenu;

    [Header("Player Components")]
    private Animator PlayerAnim;
    private Rigidbody2D PlayerRB;
    private SpriteRenderer PlayerSprite;

    [Header("Player Attributes")]
    public float Speed;
    public float JumpForce;
    public float JumpSpeed;
    public bool MovingLeft;
    public bool MovingRight;
    public bool lastDirectionRight;
    public bool slamming;
    public float slideSpeed;

    // public bool CurrentlyJumping = false;
    public bool Grounded = true;
    public bool ableToMove = true;
    private float jumpGoodFrames;
    [SerializeField] private int JumpCount;
    public int AvailableJumps;
    public bool sliding = false;
    [SerializeField] private bool gripping;
    //public bool crouching;
    //private int slideFrames = 0;
    [SerializeField] private bool canWalk;

    //public bool slideUnlocked = false;
    //private bool busy;

    [Header("Misc")]
    private int trueFrames;
    //public string lastRoomSaved;
    //private int fallFrames = 0;
    //private bool falling;

    [SerializeField]
    public bool[] MovementUnlockables;
    public bool[] MiscUnlockables;
    public static PlayerMovement instance;
    private GameObject Spawner;

    [SerializeField] public PlayerSOScript Values;
    [SerializeField] private GameObject CrouchHB;
    public Vector2 climbPosition;
    public bool OnSaveStation;
    public bool OnElevator;
    //public GameObject Camera;

    [Header("Camera Stuff")]
    public CameraFollowObject cameraFollowObject;
    [SerializeField] private GameObject cameraFollowGO;
   // private float fallSpeedYDampingChangeThreshold;
    public float thingy;
    public bool CanMoveCam;
    public Vector3 BackFootOffset;
    [SerializeField] AimScript AimingScript;
    [SerializeField] private bool coyoteTime;
    private int coyoteTimeFrames;
    [SerializeField] private bool LastGroundIsLedge;
    //[SerializeField] private GameObject TransitionPanel;
    /*
    Movement Unlockables are:
    Slide
    Wall Jump
    Double Jump
        When double jump gets unlocked, set unlocked [2] to true, then set available jumps to 2
    
    
    */
    /*
    Misc Unlockables are:
    Slam
    Ledge Grab
    */
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //Grounded = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //CanMoveCam = false;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        moveActionRight = InputSystem.actions.FindAction("Move/WalkRight");
        moveActionRight.performed += ctx => StartMovingRight();
        moveActionLeft = InputSystem.actions.FindAction("Move/WalkLeft");
        moveActionLeft.performed += ctx => StartMovingLeft();
        // moveActionCrouch = InputSystem.actions.FindAction("Move/Crouch");
        // moveActionCrouch.performed += ctx => StartCrouching();
        // moveActionCrouch.canceled += ctx => EndCrouch();
        Jump = InputSystem.actions.FindAction("Move/Jump");
        Jump.performed += ctx => StartJump();
        Jump.canceled += ctx => EndUpwardMomentum();
        Slide = InputSystem.actions.FindAction("Move/Slide");
        Slide.performed += ctx => StartSlide();
        Slide.canceled += ctx => EndSlide();
        OpenMenu = InputSystem.actions.FindAction("UI/PauseMenu");
        OpenMenu.performed += ctx => ToggleMenu();
        //CamToggle = InputSystem.actions.FindAction("Camera/Toggle");
        //CamToggle.performed += ctx => ToggleCamera();
        //CamToggle.canceled += ctx => EndToggleCamera();
        PlayerRB = gameObject.GetComponent<Rigidbody2D>();
        PlayerAnim = gameObject.GetComponent<Animator>();
        PlayerSprite = gameObject.GetComponent<SpriteRenderer>();
        // Speed = Values.speed;
        //JumpForce = Values.JumpForce;
        //JumpSpeed = Values.JumpSpeed;
        //JumpCount = Values.JumpCount;
        cameraFollowObject = cameraFollowGO.GetComponent<CameraFollowObject>();
        //GameObject Spawner()
        // transform.localScale = Values.currentRotation;
        //CameraManager.instance.enabled = true;
        //fallSpeedYDampingChangeThreshold = CameraManager.instance.fallSpeedYDampingChangeThreshold;
        canWalk = true;
        gripping = false;
        Grounded = true;
        //PlayerAnim.SetBool("Idle", true);
    }
    void ToggleMenu()
    {
        if (!AimingScript.Aiming)
        {
            
        InGameMenuController.instance.ToggleMenu();
        }
    }
    public void Recoil()
    {
        //Grounded = false;
        PlayerRB.gravityScale = 1;
        if (transform.rotation != Quaternion.Euler(0f, 0f, 0f))

        {
            PlayerRB.linearVelocity = 0.05f * new Vector2(25, 25);
            //PlayerRB.linearVelocity = 0.15f * new Vector2(25, 25);
        }
        else if (transform.rotation == Quaternion.Euler(0f, 0f, 0f))
        {
            PlayerRB.linearVelocity = 0.05f * new Vector2(-25, -25);
            // PlayerRB.linearVelocity = 0.15f * new Vector2(-25, -25);
        }
    }
    /*public void Spawn(bool Loaded)
    {
        GameObject Spawner = GameObject.Find("Spawner");
        //if (Loaded)
        //{

       // Spawner.GetComponent<SpawnerScript>().PlayerCheck(Loaded, gameObject);
       Spawner.GetComponent<SpawnerScript>().PlayerCheck();
       // }
       // else
        //{
         
       // }
        
        //fallSpeedYDampingChangeThreshold = CameraManager.instance.fallSpeedYDampingChangeThreshold;
    }*/
    //void
    // Update is called once per frame
    void Update()
    {
        if (ableToMove)
        {
            CheckForMovement();
        }
        /* if (sliding)
         {
             if (moveActionRight.WasReleasedThisFrame())
             {
                 if (!MovingLeft && !sliding)
                 {
                     PlayerAnim.SetBool("Running", false);
                     PlayerAnim.SetBool("Idle", true);
                     //PlayerRB.linearVelocityX = 0;
                 }

                 MovingRight = false;
             }
             else if (moveActionLeft.WasReleasedThisFrame())
             {
                 if (!MovingRight && !sliding)
                 {
                     PlayerAnim.SetBool("Running", false);
                     PlayerAnim.SetBool("Idle", true);

                     //PlayerRB.linearVelocityX = 0;
                 }

                 MovingLeft = false;
             }
         }*/

        RaycastHit2D hitDown = Physics2D.Raycast(transform.position + BackFootOffset, -Vector2.up, thingy, LayerMask.GetMask("Ground"));
        RaycastHit2D hitDown2 = Physics2D.Raycast(transform.position - BackFootOffset, -Vector2.up, thingy, LayerMask.GetMask("Ground"));
        //RaycastHit2D hitDown = Physics2D.Raycast(transform.position, -Vector2.up, thingy, LayerMask.GetMask("Ground"));
        Debug.DrawRay(transform.position + BackFootOffset, -Vector2.up * thingy, Color.red);
        //Debug.DrawRay(hitDown);
        Debug.DrawRay(transform.position - BackFootOffset, -Vector2.up * thingy, Color.red);
        //Debug.DrawRay(transform.position, -Vector2.up * thingy, Color.red);
        //Backfoot offset when turned to the left, lets the player not be grounded or move 
        if (hitDown)
        {
            if (hitDown.collider.gameObject.name.Contains("Floor") && !hitDown.collider.gameObject.name.Contains("Ledge"))
            {

                Grounded = true;
                canWalk = true;
                /*if (!moveActionRight && !moveActionRight)
                {
                    PlayerRB.linearVelocity = new Vector2(0, 0);

                }*/
                if (LastGroundIsLedge)
                {
                    LastGroundIsLedge = false;
                }
                PlayerAnim.SetBool("Falling", false);
            }
            if (hitDown.collider.gameObject.name.Contains("Ledge"))
            {
                LastGroundIsLedge = true;
                Grounded = true;
                canWalk = true;
                PlayerAnim.SetBool("Falling", false);
            }
            if (hitDown.collider.gameObject.name.Contains("Door"))
            {
                Debug.Log("what");
            }

        }

        else if (hitDown2)
        {
            if (hitDown2.collider.gameObject.name.Contains("Floor") && !hitDown2.collider.gameObject.name.Contains("Ledge"))
            {

                Grounded = true;
                canWalk = true;

                if (LastGroundIsLedge)
                {
                    LastGroundIsLedge = false;
                }
                PlayerAnim.SetBool("Falling", false);
            }
            if (hitDown2.collider.gameObject.name.Contains("Ledge"))
            {
                LastGroundIsLedge = true;
                Grounded = true;
                canWalk = true;
                PlayerAnim.SetBool("Falling", false);
            }
            if (hitDown2.collider.gameObject.name.Contains("Door"))
            {
                Debug.Log("what");
            }
        }


        else
        {
            if (LastGroundIsLedge)
            {
                coyoteTime = true;
            }
            Grounded = false;
            canWalk = false;
            if (!slamming)
            {
                PlayerRB.gravityScale = 1f;
            }
        }

        if (gripping)
        {
            Grounded = false;
            PlayerRB.gravityScale = 0;
            PlayerRB.linearVelocityY = 0;
        }
        if (coyoteTime)
        {
            coyoteTimeFrames++;
            if (coyoteTimeFrames >= 5)
            {
                coyoteTime = false;
                //coyoteTimeFrames = 0;
                //Debug.Log("coyote time is gone");
            }
        }


        

        CheckForRelease();
    }

    void CheckForRelease()
    {
        if (moveActionRight.WasReleasedThisFrame())
        {
            //if (!MovingLeft && !sliding && !AimingScript.Aiming)
            if (!MovingLeft && !sliding)
            {
                PlayerAnim.SetBool("Running", false);
                PlayerAnim.SetBool("Idle", true);
                PlayerRB.linearVelocityX = 0;
            }
            if (sliding)
            {
                PlayerAnim.SetBool("Running", false);
            }

            MovingRight = false;
        }
        else if (moveActionLeft.WasReleasedThisFrame())
        {
            //if (!MovingRight && !sliding && !AimingScript.Aiming)
            if(!MovingRight && !sliding)
            {
                PlayerAnim.SetBool("Running", false);
                PlayerAnim.SetBool("Idle", true);

                PlayerRB.linearVelocityX = 0;
            }

            MovingLeft = false;
            if (sliding)
            {
                PlayerAnim.SetBool("Running", false);
            }

        }
        /*if (QueueReleaseLeft)
        {
            if (!MovingRight)
            {
                PlayerAnim.SetBool("Running", false);
                PlayerAnim.SetBool("Idle", true);

            }
        }
        else if (QueueReleaseRight)
        {
            if (!MovingLeft)
            {

            PlayerAnim.SetBool("Running", false);
            PlayerAnim.SetBool("Idle", true);
            }

        }*/
        //else if (moveActionCrouch.WasReleasedThisFrame())
        //{
        //PlayerAnim.SetBool()
        //}
    }

    void CheckForMovement()
    {
        /*if (PlayerRB.linearVelocityY < fallSpeedYDampingChangeThreshold && !CameraManager.instance.isLerpingYDamping && !CameraManager.instance.lerpedFromPlayerFalling)
        {
            CameraManager.instance.LerpYDamping(true);
            // fallFrames++;
            //if (fallFrames >= 15 && !Grounded && !gameObject.GetComponent<PlayerAttack>().attacking)
            //{
            //  PlayerAnim.SetBool("Falling", true);
            //  PlayerRB.gravityScale = 1.5f;

            //}
        }*/
        //if (PlayerRB.linearVelocityY <0 && PlayerRB.linearVelocityY > 0)
        //{
        RaycastHit2D hitDown = Physics2D.Raycast(transform.position, -Vector2.up, thingy, LayerMask.GetMask("Ground"));
        Debug.DrawRay(transform.position, -Vector2.up * thingy, Color.red);
        if (hitDown)
        {
            if (hitDown.collider.gameObject.name.Contains("Floor"))
            {

                if (PlayerRB.linearVelocityY < 0.01)
                {
                    //if (JumpCount > 0)
                    //{

                    EndJump();
                    //}
                }

            }

        }
        else
        {
            Grounded = false;
            canWalk = false;
            if (PlayerRB.linearVelocityY < 0 && !PlayerAttack.instance.attacking)
            {
                //PlayerAnim.SetBool("Falling", true);
            }
        }
        //}
        if (PlayerRB.linearVelocityY >= 0f && !CameraManager.instance.isLerpingYDamping && CameraManager.instance.lerpedFromPlayerFalling)
        {

            CameraManager.instance.lerpedFromPlayerFalling = false;
            CameraManager.instance.LerpYDamping(false);
        }
        if (!sliding)
        {
            if (moveActionRight.IsPressed() && MovingRight)
            {
                if (PlayerAnim.GetBool("Crouching"))
                {

                }
                else if (!slamming)
                {

                    PlayerRB.linearVelocityX = Speed;
                    
                    //Debug.Log(PlayerRB.linearVelocityX);
                    //Debug.Log("Move normal speed");
                }
                 if (AimingScript.Aiming)
                {
                    PlayerRB.linearVelocityX = Speed / 2;
                    
                    //Debug.Log(PlayerRB.linearVelocityX);
                }


                /*if (PlayerAnim.GetBool("Falling"))
                {
                    PlayerRB.linearVelocityX = JumpSpeed;
                }
                else
                {
                    if (PlayerAnim.GetBool("Crouching"))
                    {

                    }
                    else
                    {

                    PlayerRB.linearVelocityX = Speed;
                    }
                }*/
            }

            if (moveActionLeft.IsPressed() && MovingLeft)
            {
                if (PlayerAnim.GetBool("Crouching"))
                {

                }
                else if (!slamming)
                {
                    PlayerRB.linearVelocityX = -Speed;
                    //Debug.Log(PlayerRB.linearVelocityX);
                    //Debug.Log("Move normal speed");
                }
                 if (AimingScript.Aiming)
                {
                    PlayerRB.linearVelocityX = -Speed / 2;
                    //Debug.Log(PlayerRB.linearVelocityX);
                }
                //else 
                // {
                //   PlayerRB.linearVelocityX = -JumpSpeed;
                //  Debug.Log("Move jumpSpeed");
                //}
                /*if (PlayerAnim.GetBool("Falling"))
                //{
                    PlayerRB.linearVelocityX = -JumpSpeed;
                //}
                //else
                //{
                    if (PlayerAnim.GetBool("Crouching"))
                    {

                    }
                    else
                    {

                    PlayerRB.linearVelocityX = -Speed;
                    }
                   // Debug.Log("Moving left");

                }*/
            }
            /*RaycastHit2D hitDown = Physics2D.Raycast(transform.position, -Vector2.up, .5f, LayerMask.GetMask("Ground"));
            Debug.DrawRay(transform.position, -Vector2.up *.5f, Color.red);
            if (hitDown)
            {
                //if hitdown gameObject.tag 
                if (hitDown.collider.gameObject.name.Contains("Floor"))
                {
                    //Grounded = true;
                    //PlayerRB.linearVelocityY = 0;
                    PlayerRB.gravityScale = 0;
                }
                else 
                {
                    Grounded = false;
                    PlayerRB.gravityScale = 1;
                }
                Debug.Log(hitDown.collider.gameObject.name);
            }*/

            //RaycastHit2D hitup 
            //if (moveActionCrouch.IsPressed() && !MovingRight && !MovingLeft)
            //{
            //Debug.Log("I should be Crouching");

            //}
        }
    }

    void StartMovingRight()
    {
        if (ableToMove && canWalk)
        {
            MovingRight = true;
            lastDirectionRight = true;
            MovingLeft = false;
            //if (gameObject.GetComponent<PlayerAttack>().attacking)
            //{
            //gameObject.GetComponent<PlayerAttack>().QueueRightTurn = true;
            //}
            //else
            // {
            cameraFollowObject.CallTurn();
            if (transform.rotation != Quaternion.Euler(0f, 0f, 0f))
            {
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                //BackFootOffset = BackFootOffset * -1;
                BackFootOffset.x = -0.115f;
                // transform.Rotate(new Vector3(0f, 180f, 0f));
            }
            // }
            if (Grounded && !PlayerAttack.instance.attacking && !AimingScript.Aiming)
            {
                PlayerAnim.SetBool("Running", true);
                PlayerAnim.SetBool("Idle", false);
            }
            //if youre in the sky for a speific amount of time, fall
            //when you fall, change the movement things to -fallspeed
        }
    }

    void StartMovingLeft()
    {
        if (ableToMove && canWalk)
        {
            MovingLeft = true;
            lastDirectionRight = false;
            MovingRight = false;
            
            //if (gameObject.GetComponent<PlayerAttack>().attacking)
            //{
            //gameObject.GetComponent<PlayerAttack>().QueueLeftTurn = true;
            //}
            //else
            //{
            cameraFollowObject.CallTurn();
            if (transform.rotation == Quaternion.Euler(0f, 0f, 0f))
            {
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                //BackFootOffset = BackFootOffset * -1;
                BackFootOffset.x = 0.115f;
                //transform.Rotate(new Vector3(0f, 180f, 0f));
            }
            //}

            if (Grounded && !PlayerAttack.instance.attacking && !AimingScript.Aiming)
            {
                PlayerAnim.SetBool("Running", true);
                PlayerAnim.SetBool("Idle", false);
            }

        }
    }
    void StartCrouching()
    {
        if (ableToMove)
        {
            /*if (Grounded)
            {
                //ableToMove = false;
                //transform.GetChild(1).gameObject.SetActive(true);
            CrouchHB.SetActive(true);
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
                //PlayerRB.enabled = false;
                //gameObject.GetComponent<Rigidbody2D>().enabled = false;
                //PlayerAnim.SetBool("Crouching", true);
                //PlayerAnim.SetBool("Idle", false);
                if (MovingLeft || MovingRight)
                {
                    PlayerAnim.SetBool("Running", false);
                    PlayerAnim.SetBool("Crouching", true);
                }
                else
                {
                    PlayerAnim.SetBool("Idle", false);
                    PlayerAnim.SetBool("Crouching", true);
                }

            MovingLeft = false;
            MovingRight = false;
                canWalk = false;
                PlayerRB.linearVelocityX = 0;
            }*/
            //else if (gripping)
            if (gripping)
            {

                PlayerAnim.SetBool("Falling", false);
                gripping = false;
                PlayerRB.gravityScale = 1;
            }
            else if (!Grounded && MiscUnlockables[0] == true)
            {
                slamming = true;
                PlayerRB.gravityScale = 4f;
                PlayerRB.linearVelocityX = 0;
            }
            //transform.GetChild(1).gameObject.SetActive(true);
            //CrouchHB.SetActive(true);
            //gameObject.GetComponent<BoxCollider2D>().enabled = false;
            //PlayerRB.enabled = false;
            //gameObject.GetComponent<Rigidbody2D>().enabled = false;
            //PlayerAnim.SetBool("Crouching", true);
            //if (MovingLeft || MovingRight)
            //{
            //  PlayerAnim.SetBool("Running", false);
            // PlayerAnim.SetBool("Crouching", true);
            //}

            //MovingLeft = false;
            //MovingRight = false;
            //canWalk = false;
        }
    }
    void StartJump()
    {
        if (OnSaveStation)
        {
            SaveLoad.instance.Save();
            //GameObject SaveStation = GameObject.Find("SaveStation");
            //SaveStation.GetComponent<SaveLoad>().Save();
        }
        if (OnElevator)
        {
            List<Collider2D> colliders = new List<Collider2D>();
            Collider2D myCollider = gameObject.GetComponent<BoxCollider2D>();
            int count = myCollider.GetContacts(colliders);
            for (int i = 0; i < count; i++)
            {
                if (colliders[i].name.Contains("Staircase"))
                {
                    colliders[i].gameObject.transform.GetChild(0).GetComponent<TransitionScript>().CoolTrans();
                }
                //Debug.Log(colliders[i].name);
            }

            //Collider2D[] touchingcolliders = gameObject.GetComponent<BoxCollider2D>();
            Debug.Log("Move to next scene");
        }
        else
        {
            if (ableToMove)
            {
                if (Grounded || coyoteTime)
                {
                    if (JumpCount < AvailableJumps)
                    {
                        PlayerRB.AddForce(transform.up * JumpForce, ForceMode2D.Impulse);
                        PlayerAnim.SetTrigger("Jumping");
                        PlayerAnim.SetBool("Idle", false);
                        //Grounded = false;
                        //Jumping = true;
                        PlayerRB.gravityScale = 1;
                        JumpCount++;
                    }

                }
                else if (MovementUnlockables[2] == true && (JumpCount < AvailableJumps))
                {
                    PlayerRB.AddForce(transform.up * JumpForce, ForceMode2D.Impulse);
                    PlayerAnim.SetBool("Idle", false);
                    PlayerRB.gravityScale = 1;
                    JumpCount++;
                    //PlayerAnim.Play("jump", -1, 0f);
                    // JumpCount++;
                }
                canWalk = false;
                //CrouchHB.GetComponent<BoxCollider2D>().offset = new Vector2(0, 0);
                /*make another else if once you do wall logic
                else if (Unlockables[2] == true))
                {

                PlayerRB.AddForce(transform.up * JumpForce, ForceMode2D.Impulse);
                PlayerAnim.SetBool("Jumping", true);

                CurrentlyJumping = true;
                }
                */
                //}
                //Camera.GetComponent<CameraFollow>().movingUp = true;
            }
            if (gripping)
            {
                gripping = false;
                transform.position = Vector2.Lerp(transform.position, climbPosition, 1f);
                EndJump();
            }

            //CREATE COYOTE TIME and jump buffering
            //create a timer when youre falling, if the jump button is pressed
            //and the player touches the ground before the timer ends(5 frames), jump when getting on the ground

            //put this code in jump script
            //create a timer after leaving the ground (5 frames)
            // if (playervelocityY < 0  && (playervelocityX > || <0) && timer < ground leave timer)
            //Jump
            //fallFrames = 0;

        }

    }
    void EndUpwardMomentum()
    {
        if (PlayerRB.linearVelocityY >= 0.01f)
        {
            PlayerRB.linearVelocityY = 0;
        }
    }

    void StartSlide()
    {
        if (Grounded && !PlayerAttack.instance.attacking && MovementUnlockables[0] == true)
        {
            if (transform.localScale.x == 1)
            {
                PlayerRB.AddForce(transform.right * new Vector2(slideSpeed, 0), ForceMode2D.Impulse);
            }
            else if (transform.localScale.x == -1)
            {
                PlayerRB.AddForce(transform.right * new Vector2(-slideSpeed, 0), ForceMode2D.Impulse);
            }
            CrouchHB.SetActive(true);
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            sliding = true;
            PlayerAnim.SetBool("Sliding", true);
            PlayerAnim.SetBool("Idle", false);
            ableToMove = false;
            canWalk = false;
            PlayerAttack.instance.ableToAttack = false;
            RaycastHit2D hitDown = Physics2D.Raycast(transform.position, -Vector2.up);
            RaycastHit2D hitUp = Physics2D.Raycast(transform.position, Vector2.up);
            //ableToMove = false;
        }
    }

    void EndSlide()
    {
        if (Grounded && !PlayerAttack.instance.attacking && MovementUnlockables[0] == true)
        {
            ableToMove = true;
            sliding = false;
            PlayerAnim.SetBool("Sliding", false);
            gameObject.GetComponent<BoxCollider2D>().enabled = true;
            CrouchHB.SetActive(false);
            if (!MovingLeft && !MovingRight)
            {
                PlayerAnim.SetBool("Idle", true);
                PlayerRB.linearVelocityX = 0;
            }
            else if (MovingLeft || MovingRight)
            {
                PlayerAnim.SetBool("Running", true);
                //PlayerRB.linearVelocityX = Speed;
            }
            // slideFrames = 0;
            PlayerAttack.instance.ableToAttack = true;
            canWalk = true;
        }

    }

    public void EndJump()
    {
        PlayerAnim.SetBool("Falling", false);
        //PlayerAnim.SetBool("Jumping", false);
        //PlayerAnim.SetTrigger("Jumping");

        if (!MovingLeft && !MovingRight)
        {
            //PlayerAnim.SetBool("Idle", true);
        }
        else if (MovingLeft || MovingRight)
        {
            PlayerAnim.SetBool("Running", true);
        }
        //Camera.GetComponent<CameraFollow>().movingUp = false;
        //PlayerRB.linearVelocityX = 0;
        // fallFrames = 0;
        PlayerRB.linearVelocityY = 0;
        PlayerRB.gravityScale = 1;
        //CurrentlyJumping = false;
        Grounded = true;
        JumpCount = 0;
        canWalk = true;
        //
        slamming = false;
        //coyoteTime = false;
        CrouchHB.GetComponent<BoxCollider2D>().offset = new Vector2(0, 0);

        //falling = false;
    }
    public void EndCrouch()
    {
        if (ableToMove)
        {

            PlayerAnim.SetBool("Crouching", false);
            if (MovingRight || MovingLeft)
            {
                PlayerAnim.SetBool("Running", true);
            }
            else if (!MovingRight && !MovingLeft)
            {
                PlayerAnim.SetBool("Idle", true);
            }
            //gameObject.GetComponent<Rigidbody2D>().enabled = true;
            //PlayerRB.enabled = true;
            gameObject.GetComponent<BoxCollider2D>().enabled = true;
            CrouchHB.SetActive(false);
            //transform.GetChild(1).gameObject.SetActive(false);
            canWalk = true;
            //ableToMove = true;
        }
    }
    /*void ToggleCamera()
    {
        CanMoveCam = true;
    }
    void EndToggleCamera()
    {
        CanMoveCam = false;
    }
    */
    /*public void Transition()
    {
        // Values.speed = Speed;
        //Values.JumpForce = JumpForce;
        //Values.JumpSpeed = JumpSpeed;
        //Values.JumpCount = JumpCount;
        //Values.currentRotation = transform.localScale;
        //TransitionPanel.GetComponent<Animator>().SetTrigger("Start");
    }*/
    public void GrabLedge()
    {
        if (MiscUnlockables[1] == true)
        {

            gripping = true;
        }
        //Debug.Log("Grab ledge");
    }
    //void OnCollisionExit2D(Collision2D collision)
    //{
    //  if (collision.gameObject.name.Contains("Ledge"))
    // {
    //   coyoteTime = true;
    // }
    // }
    //void OnCollision2D (Collision2D coll)
    //{
    //  Debug.Log(coll.gameObject.name);
    //}
    public void StopAllMovement()
    {
        ableToMove = false;
        InputSystem.actions.FindActionMap("Move").Disable();
        PlayerRB.gravityScale = 0;
        PlayerRB.linearVelocity = new Vector3(0, 0, 0);
        //foreach (AnimatorControllerParameter state in PlayerAnim.parameters)
        //{
        //if ()
        //PlayerAnim.SetBool(state.name, false);
        //}
        PlayerAnim.speed = 0;
        
        //PlayerAnim.GetCurrentAnimatorClipInfo(0);
    }
    public void AllowMovement()
    {
        ableToMove = true;
        InputSystem.actions.FindActionMap("Move").Enable();
        PlayerRB.gravityScale = 1;
        PlayerAnim.speed = 1;
    }

}
