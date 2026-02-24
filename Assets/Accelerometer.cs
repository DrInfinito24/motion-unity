using UnityEngine;
using UnityEngine.UI;

public class Example : MonoBehaviour
{

    public GameObject XAccel;
    public GameObject YAccel;

    private Text XText;

    private Text YText;
    


    void Update()
    {
        XText = XAccel.GetComponent<Text>();
        YText = YAccel.GetComponent<Text>();

        YText.text = (-Input.acceleration.y).ToString();
        XText.text= (Input.acceleration.x).ToString();

    }
}