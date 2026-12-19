using UnityEngine;
namespace InfeccionFPS {
 [RequireComponent(typeof(CharacterController))]
 public sealed class FPSPlayerController:MonoBehaviour {
  [SerializeField]Transform cameraPivot;[SerializeField]Camera playerCamera;
  [SerializeField]float walkSpeed=4.2f,sprintSpeed=6.3f,crouchSpeed=2.1f,jumpHeight=1.05f,gravity=-22f,lookSensitivity=.11f,maxPitch=83f;
  CharacterController controller;Vector2 moveInput,lookInput;float pitch,verticalVelocity;bool sprintHeld,crouchHeld,jumpQueued;float standingHeight;Vector3 standingCenter;
  void Awake(){controller=GetComponent<CharacterController>();standingHeight=controller.height;standingCenter=controller.center;if(playerCamera==null)playerCamera=GetComponentInChildren<Camera>();}
  void Update(){if(GameManager.Instance!=null&&GameManager.Instance.IsGameOver)return;ReadDesktopInput();Move();Look();}
  void ReadDesktopInput(){Vector2 m=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));if(m.sqrMagnitude>.01f)moveInput=Vector2.ClampMagnitude(m,1);if(Input.GetKeyDown(KeyCode.LeftShift))SetSprint(true);if(Input.GetKeyUp(KeyCode.LeftShift))SetSprint(false);if(Input.GetKeyDown(KeyCode.C))ToggleCrouch();if(Input.GetButtonDown("Jump"))jumpQueued=true;if(Input.GetMouseButton(1))lookInput+=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"));}
  void Move(){Vector3 planar=transform.right*moveInput.x+transform.forward*moveInput.y;float speed=crouchHeld?crouchSpeed:sprintHeld?sprintSpeed:walkSpeed;if(controller.isGrounded&&verticalVelocity<0)verticalVelocity=-2;if(jumpQueued&&controller.isGrounded&&!crouchHeld)verticalVelocity=Mathf.Sqrt(jumpHeight*-2*gravity);verticalVelocity+=gravity*Time.deltaTime;controller.Move((planar*speed+Vector3.up*verticalVelocity)*Time.deltaTime);moveInput=Vector2.zero;jumpQueued=false;}
  void Look(){Vector2 d=lookInput*lookSensitivity;transform.Rotate(Vector3.up*d.x);pitch=Mathf.Clamp(pitch-d.y,-maxPitch,maxPitch);if(cameraPivot!=null)cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);lookInput=Vector2.zero;}
  public void SetMoveInput(Vector2 v)=>moveInput=Vector2.ClampMagnitude(v,1);public void AddLookInput(Vector2 d)=>lookInput+=d;public void SetSprint(bool v)=>sprintHeld=v;public void ToggleCrouch()=>SetCrouch(!crouchHeld);public void Jump()=>jumpQueued=true;
  public void SetCrouch(bool v){if(crouchHeld==v)return;crouchHeld=v;if(controller==null)return;controller.height=v?standingHeight*.62f:standingHeight;controller.center=v?standingCenter*.62f:standingCenter;}
 }
}