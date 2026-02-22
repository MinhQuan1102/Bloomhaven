using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ShieldSystem))]
public class ShieldSystemVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textShieldValue;
    [SerializeField] private TextMeshProUGUI textRetaliateValue;
    [SerializeField] private Image imageShield;
    [SerializeField] private Image imageRetaliate;
    private ShieldSystem shieldSystem;

    private void Awake()
    {
        shieldSystem = GetComponent<ShieldSystem>();
        imageShield.gameObject.SetActive(false);
        imageRetaliate.gameObject.SetActive(false);
        textShieldValue.gameObject.SetActive(false);
        textRetaliateValue.gameObject.SetActive(false);
    }

    private void Start()
    {
        shieldSystem.OnGainedShield += ShieldSystem_OnGainedShield;
        shieldSystem.OnGainedRetaliate += ShieldSystem_OnGainedRetaliate;
    }


    private void ShieldSystem_OnGainedShield(object sender, int shieldAmount)
    {
        if (shieldAmount > 0)
        {
            imageShield.gameObject.SetActive(true);
            textShieldValue.gameObject.SetActive(true);
            textShieldValue.text = shieldAmount.ToString();
        }
        else
        {
            imageShield.gameObject.SetActive(false);
            textShieldValue.gameObject.SetActive(false);
        }
    }

    private void ShieldSystem_OnGainedRetaliate(object sender, int retaliateAmount)
    {
        if (retaliateAmount > 0)
        {
            imageRetaliate.gameObject.SetActive(true);
            textRetaliateValue.gameObject.SetActive(true);
            textRetaliateValue.text = retaliateAmount.ToString();
        }
        else
        {
            imageRetaliate.gameObject.SetActive(false);
            textRetaliateValue.gameObject.SetActive(false);
        }
    }

}
