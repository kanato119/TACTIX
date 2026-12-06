using UnityEngine;

public class OnEnter : MonoBehaviour
{
    [SerializeField] private PlayerJump playerJump;

    private void OnTriggerStay(Collider other)
    {


        if(other.gameObject.CompareTag("Ground"))
        {
            Debug.Log("地面と触れている");

            playerJump.SetGrounded(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("地面と離れている");
        playerJump.SetGrounded(false);
    }
}
