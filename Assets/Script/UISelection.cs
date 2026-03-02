//Necesarias
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
//Opcionales
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System;

public class UISelection : MonoBehaviour
{
    public static bool gazedAt;
    [SerializeField]
    public float fillTime = 5f;
    public Image radialImage;
    public UnityEvent onFillComplete; //Evento genérico que se asigna al terminar la carga

    private Coroutine fillCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gazedAt = false;
        radialImage.fillAmount = 0;
    }

    public void OnPointerEnter()
    {
        gazedAt = true;
        if (fillCoroutine != null)
        {
            StopCoroutine(fillCoroutine);
        }
        fillCoroutine = StartCoroutine(fillRadial());
    }

    public void OnPointerExit()
    {
        gazedAt = false;
        if (fillCoroutine != null)
        {
            StopCoroutine(fillCoroutine); //Detiene el llenado
            fillCoroutine = null;
        }
        radialImage.fillAmount = 0f;//Reinicia el llenado a 0
    }

    private IEnumerator fillRadial()
    {
        float elapsedTime = 0f;
        while (elapsedTime < fillTime)
        {
            if(!gazedAt)
            {
                yield break;
            }
            //elapsedTime = elapsedTime + Time.deltaTime;
            elapsedTime += Time.deltaTime;
            radialImage.fillAmount  = Mathf.Clamp01(elapsedTime/fillTime);

            yield return null;
        }

        //El evento a ejecutar
        onFillComplete?.Invoke();

        //Console.WriteLine(gazedAt ? "Verdadero" : "Falso");
    }
    void Update()
    {
        
    }
}
