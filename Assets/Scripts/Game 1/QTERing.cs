using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QTERing : MonoBehaviour
{
    [HideInInspector]
    public float value;
    private float minValue;
    private float maxValue;
    private float fillSpd = 1;
    [HideInInspector]
    public bool filling;
    private Animator ani;
    public Image ring;
    public Transform pointer;
    public Transform minPointer;
    public Transform maxPointer;
    private Vector2 oriPos;
    private bool specialRing;

    private void Start()
    {
        ani = GetComponent<Animator>();
        value = 0;
        minValue = 0;
        maxValue = 0;
        filling = false;
        oriPos = transform.position;
    }

    private void Update()
    {
        if (filling)
        {
            value += Time.deltaTime * fillSpd;
        }

        ring.fillAmount = value;
        float angle = value * 360;
        pointer.rotation = Quaternion.Euler(0, 0, -angle);

        if (specialRing)
        {
            if (Input.GetKeyDown(KeyCode.Space) || value > 1)
            {
                Activate();
            }
        }
    }

    public void SimpleEnable()
    {
        if (!specialRing)
        {
            Enable(0.5f, 0.1f);
            specialRing = true;
        }
    }

    public void Enable(float spd, float gap)
    {
        value = 0;
        filling = true;
        ani.SetTrigger("Enable");
        fillSpd = spd;
        minValue = Random.Range(0.5f, 0.75f);
        minPointer.rotation = Quaternion.Euler(0, 0, -minValue * 360);
        maxValue = Mathf.Min(minValue + gap, 1);
        maxPointer.rotation = Quaternion.Euler(0, 0, -maxValue * 360);
    }

    public void Activate()
    {
        filling = false;
        ani.SetTrigger("Activate");

        if (specialRing)
        {
            if (value > minValue && value < maxValue)
            {
                FindObjectOfType<SceneFader>().FadeTo("1Main");
                PlayerPrefs.DeleteAll();
            }
            else
            {
                specialRing = false;
                StartCoroutine(Shake(0.2f, 0.5f));
            }
        }
        else
        {
            if (value > minValue && value < maxValue)
            {
                FindObjectOfType<QTEManager>().ActivateQTE(true);
            }
            else
            {
                FindObjectOfType<QTEManager>().ActivateQTE(false);
                StartCoroutine(Shake(0.2f, 0.5f));
            }
        }
    }

    IEnumerator Shake(float time, float magnitude)
    {
        float t = 0;

        while (t <= time)
        {
            t += Time.deltaTime;
            transform.position = new(oriPos.x + Random.Range(magnitude, -magnitude)
                , oriPos.y + Random.Range(magnitude, -magnitude));
            yield return null;
        }

        transform.position = oriPos;
    }
}
