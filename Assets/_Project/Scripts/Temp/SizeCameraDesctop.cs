using UnityEngine;
using YG;

public class SizeCameraDesctop : MonoBehaviour
{
    bool isMobileDevice;


    private void Start()
    {
        isMobileDevice = YG2.envir.isMobile;

        if (!isMobileDevice)
            Camera.main.orthographicSize = 4;
    }
}
