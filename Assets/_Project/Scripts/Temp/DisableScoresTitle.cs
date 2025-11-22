using UnityEngine;
using YG;

public class DisableScoresTitle : MonoBehaviour
{
    bool isDesctopDevice;

    private void Start()
    {
        isDesctopDevice = YG2.envir.isDesktop;
        if(isDesctopDevice )
            gameObject.SetActive( false );
    }
}
