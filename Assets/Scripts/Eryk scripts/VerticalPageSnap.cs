using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class VerticalPageSnap : MonoBehaviour, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float snapSpeed = 8f;
    [SerializeField] private float threshold = 0.2f;

    [Header("Scroll Hint")]
    [SerializeField] private float hintDelay = 5f;
    [SerializeField] private float hintAmount = 0.035f;
    [SerializeField] private float hintSpeed = 2.5f;


    private float targetPosition;
    private bool snapping;


    private float hintTimer;

    private bool showingHint;
    private bool returningHint;

    private float hintStartPosition;
    private float hintTargetPosition;

    private float hintProgress;



    private void OnEnable()
    {
        StartCoroutine(Initialize());
    }


    private IEnumerator Initialize()
    {
        yield return null;

        scrollRect.StopMovement();

        targetPosition = 1f;
        scrollRect.verticalNormalizedPosition = targetPosition;

        snapping = false;

        showingHint = false;
        returningHint = false;

        hintTimer = hintDelay;
    }



    private void OnDisable()
    {
        StopAllCoroutines();

        snapping = false;
        showingHint = false;
        returningHint = false;
    }



    private void Update()
    {
        // SNAP DE PAGINA
        if (snapping)
        {
            scrollRect.verticalNormalizedPosition =
                Mathf.Lerp(
                    scrollRect.verticalNormalizedPosition,
                    targetPosition,
                    Time.deltaTime * snapSpeed);


            if (Mathf.Abs(scrollRect.verticalNormalizedPosition - targetPosition) < 0.001f)
            {
                scrollRect.verticalNormalizedPosition = targetPosition;
                snapping = false;
            }
        }



        // TIMER HINT
        if (!snapping && !showingHint)
        {
            hintTimer -= Time.deltaTime;

            if (hintTimer <= 0f)
            {
                StartHint();
            }
        }



        // ANIMACION HINT
        if (showingHint)
        {
            hintProgress += Time.deltaTime * hintSpeed;

            float t = Mathf.SmoothStep(0f, 1f, hintProgress);


            scrollRect.verticalNormalizedPosition =
                Mathf.Lerp(
                    hintStartPosition,
                    hintTargetPosition,
                    t);



            if (hintProgress >= 1f)
            {
                if (!returningHint)
                {
                    // Empieza la vuelta
                    returningHint = true;
                    hintProgress = 0f;


                    float temp = hintStartPosition;
                    hintStartPosition = hintTargetPosition;
                    hintTargetPosition = temp;
                }
                else
                {
                    // Ha terminado la vuelta
                    showingHint = false;
                    returningHint = false;

                    hintTimer = hintDelay;
                }
            }
        }
    }



    private void StartHint()
    {
        // Posición real actual
        hintStartPosition = scrollRect.verticalNormalizedPosition;


        // Página superior: bajar
        // Página inferior: subir
        if (hintStartPosition > 0.5f)
        {
            hintTargetPosition = hintStartPosition - hintAmount;
        }
        else
        {
            hintTargetPosition = hintStartPosition + hintAmount;
        }


        hintProgress = 0f;

        showingHint = true;
        returningHint = false;
    }



    public void OnEndDrag(PointerEventData eventData)
    {
        // Cancelar hint si toca el usuario
        showingHint = false;
        returningHint = false;

        hintTimer = hintDelay;


        float current = scrollRect.verticalNormalizedPosition;


        // LOGICA ORIGINAL DE CAMBIO DE PAGINA
        if (targetPosition == 1f)
        {
            if (current < 1f - threshold)
                targetPosition = 0f;
            else
                targetPosition = 1f;
        }
        else
        {
            if (current > threshold)
                targetPosition = 1f;
            else
                targetPosition = 0f;
        }


        snapping = true;
    }
}