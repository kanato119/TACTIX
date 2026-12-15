using UnityEngine;


/// <summary>
/// 自身の設置判定
/// </summary>
public class OnEnter : MonoBehaviour
{
    [SerializeField]
    private PlayerManager _playerManager;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            Debug.Log("地面と触れている");
            _playerManager.jump.SetGrounded(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            Debug.Log("地面と離れている");
            _playerManager.jump.SetGrounded(false);
        }
    }
}
