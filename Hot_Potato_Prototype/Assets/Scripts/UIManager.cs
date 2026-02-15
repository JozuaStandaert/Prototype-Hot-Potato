using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public Image HPPlayer;
    public Image HPDummy;

    public PlayerController PlayerController;
    public TestDummyController DummyController;

    private void Awake()
    {
        HPPlayer.fillAmount = 0f; 
        HPDummy.fillAmount = 0f;
    }
    private void Update()
    {
        HPPlayer.fillAmount = PlayerController.HeatScore / 100f; 
        HPDummy.fillAmount = DummyController.HeatScore / 100f;
    }
}

