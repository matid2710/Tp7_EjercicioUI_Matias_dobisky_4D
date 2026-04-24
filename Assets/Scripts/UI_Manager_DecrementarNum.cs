using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_Manager_DecrementarNum : MonoBehaviour
{
    public TMP_InputField input_Num;
    public TextMeshProUGUI txt_Resultado;
    int num;



    // Start is called before the first frame update
    void Start()
    {
        txt_Resultado.gameObject.SetActive(false);
    }

    public void ShowOperationResults(){

        int num = int.Parse(input_Num.text);

        if (num > 0)
        {
            num = num - 1;
        }

        txt_Resultado.gameObject.SetActive(true);
        txt_Resultado.text = "El resultado es: " + num.ToString();
        input_Num.text = num.ToString();


    }

}
