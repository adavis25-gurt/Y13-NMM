using UnityEngine;

public class MenuManager : MonoBehaviour
{
    const string QR_CODE_SCENE = "QRScanner";

    public void onStartClicked()
    {
        SceneSwitcher.Instance.SwitchScene(QR_CODE_SCENE, null);
    }

    public void onExitClicked()
    {
        Application.Quit();
    }
}
