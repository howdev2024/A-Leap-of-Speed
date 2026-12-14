using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(EventTrigger))]
public class HoldButton4 : MonoBehaviour
{
    [Header("Settings")]
    public float initialDelay = 0.5f;
    public float repeatInterval = 0.1f;
    public float secondDelay = 1f;
    public float secondInterval = 0.03f;
    public static HoldButton4 selected;

    [Header("Action")]
    public UnityEvent onTrigger;
    private bool isHolding;
    private Coroutine repeatCoroutine;

    private void Update()
    {
        if (selected == this)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartHolding();
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                StopHolding();
            }
        }
    }

    public void StartHolding()
    {
        if (isHolding) return;

        isHolding = true;
        repeatCoroutine = StartCoroutine(RepeatAction());
    }

    public void StopHolding()
    {
        isHolding = false;

        if (repeatCoroutine != null)
        {
            StopCoroutine(repeatCoroutine);
            repeatCoroutine = null;
        }
    }

    private IEnumerator RepeatAction()
    {
        onTrigger.Invoke();

        yield return new WaitForSeconds(initialDelay);
        float t = 0;

        while (isHolding)
        {
            onTrigger.Invoke();

            if (t > secondDelay)
            {
                yield return new WaitForSeconds(secondInterval);
            }
            else
            {
                yield return new WaitForSeconds(repeatInterval);
                t += repeatInterval;
            }
        }

        repeatCoroutine = null;
    }

    private void OnDisable()
    {
        StopHolding();
    }

    public void SelectButton()
    {
        selected = this;
    }
}
