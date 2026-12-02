using System.Collections;
using UnityEngine;

// Твіст лабораторної 8: коли робот наступає на плиту, ворота відчиняються на openTime секунд.
public class TimedSwitch : MonoBehaviour
{
    public GameObject door;
    public float openTime = 4.0f;

    // зворотний зв'язок: плита світиться, поки ворота відчинені
    public SpriteRenderer plate;
    public Color idleColor = new Color(1f, 0.85f, 0.2f);
    public Color activeColor = new Color(0.3f, 1f, 0.4f);

    void Start()
    {
        if (plate != null)
        {
            plate.color = idleColor;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null)
        {
            return;
        }
        StopAllCoroutines();
        StartCoroutine(OpenDoorFor(openTime));
    }

    IEnumerator OpenDoorFor(float seconds)
    {
        door.SetActive(false);
        if (plate != null)
        {
            plate.color = activeColor;
        }
        yield return new WaitForSeconds(seconds);
        door.SetActive(true);
        if (plate != null)
        {
            plate.color = idleColor;
        }
    }
}
