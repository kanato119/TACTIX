using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamera : NetworkBehaviour
{

    [Range(1f, 500f)]
    [SerializeField] float Sens = 500;
    //[Range(1f, 500f)]
    //private float sensY = 500;

    public Transform orientation;



    public float xRotation = 0;
    public float yRotation = 0;

    private float xViewpointControl = -89;
    private float yViewpointControl = 89;

    [SerializeField] AudioListener audioListener;
    [SerializeField] Camera _playerCamera;

    [SerializeField] private RecoilControl recoil;
    [SerializeField] private RecoilPattern recoilPattern;

    private bool wasShooting;
    private bool isShopOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (!IsOwner) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    public override void OnNetworkSpawn()
    {

        //AudioListener audioListener = GetComponent<AudioListener>();
        //Camera camera = GetComponent<Camera>();

        //if (camera == null) return;
        //if (audioListener == null) return;
        if (_playerCamera == null)
        {
            Debug.LogError("CameraÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÅI");
            return;
        }

        if (audioListener == null)
        {
            Debug.LogError("AudioListenerÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÅI");
            return;
        }

        _playerCamera.enabled = IsOwner;
        audioListener.enabled = IsOwner;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;

        if (isShopOpen) return;


        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * Sens;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * Sens;

        yRotation += mouseX;
        xRotation -= mouseY;


        if (recoilPattern.IsShooting)
        {
            wasShooting = true;
        }
        else if (wasShooting)
        {
            xRotation -= recoilPattern.currentRecoilXPos;
            yRotation += recoilPattern.currentRecoilYPos;

            recoilPattern.ResetRecoil();

            wasShooting = false;
        }


        xRotation = Mathf.Clamp(xRotation, xViewpointControl, yViewpointControl);
        orientation.localRotation = Quaternion.Euler(0, yRotation, 0);

    }

    private void LateUpdate()
    {
        if (!IsOwner) return;

        float recoilX = recoilPattern.currentRecoilXPos;
        float recoilY = recoilPattern.currentRecoilYPos;

        float cameraX = xRotation - recoilX;
        float cameraY = yRotation + recoilY;

        cameraX = Mathf.Clamp(cameraX, xViewpointControl, yViewpointControl);

        transform.rotation = Quaternion.Euler(cameraX, cameraY, 0);
    }

    public void SetShopOpen(bool isOpen)
    {
        isShopOpen = isOpen;
    }
}
