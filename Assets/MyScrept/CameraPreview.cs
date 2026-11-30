using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
public class CameraPreview : MonoBehaviour
{
    [SerializeField] private RawImage cameraScreen;
    private WebCamTexture webCamTexture;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WebCamDevice[] devices = WebCamTexture.devices;

        if(devices.Length==0)
        {
            Debug.Log("ÉJÉÅÉâÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒ");
            return;
        }

        webCamTexture = new WebCamTexture(devices[0].name);
        cameraScreen.texture = webCamTexture;
        webCamTexture.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDisable()
    {
        if(webCamTexture != null)
        {
            webCamTexture.Stop();
        }
    }
}

