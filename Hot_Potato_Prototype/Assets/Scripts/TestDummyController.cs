using UnityEngine;

public class TestDummyController : MonoBehaviour
{
    public float HeatScore = 0f;
    [SerializeField]
    private float _heatIncreaseRate = 5f;

    private GameObject _coal;

        private void Awake()
        {
            _coal = transform.GetChild(0).gameObject;
            _coal.SetActive(false);
    }
    public void GotHit()
    {
        _coal.SetActive(true);
    }
    private void Update()
    {
        if(_coal.activeSelf)
        HeatScore += Time.deltaTime * _heatIncreaseRate;

        if(HeatScore >= 100f)
        {
            Death();
        }
    }
    private void Death()
    {
        Debug.Log("Dummy has died!");
        this.gameObject.SetActive(false);
    }
}
