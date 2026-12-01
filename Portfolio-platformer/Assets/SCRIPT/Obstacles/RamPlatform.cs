using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class RamPlatform : MonoBehaviour
{
    public GameObject Set1;
    public GameObject Set2;
    public float Timer;

    void Start()
    {
        StartCoroutine(PlatformSwitch());
    }

    IEnumerator PlatformSwitch()
    {
        while (true)
        {
            Set1.SetActive(true);
            Set2.SetActive(false);

            yield return new WaitForSeconds(Timer);

            Set1.SetActive(false);
            Set2.SetActive(true);

            yield return new WaitForSeconds(Timer);
        }
    }


}
