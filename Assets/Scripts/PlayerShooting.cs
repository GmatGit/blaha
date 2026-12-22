using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject glock17Idle;
    public GameObject glock17Firing;
    public AudioSource glockShotAudio;
    public AudioClip fireClip;
    public AudioClip emptyClip;
    public float fireRate = 0.1f;
    public int magazineSize;
    public int maxMagSize = 13;
    public bool canFire = true;
    public TextMeshProUGUI magazineSizeUI;

    void Start()
    {
        glock17Idle.SetActive(false);
        glock17Firing.SetActive(false);

        glockShotAudio = GetComponent<AudioSource>();

        magazineSize = maxMagSize;

        magazineSizeUI.SetText(magazineSize.ToString());
    }

    void Update()
    {
        magazineSizeUI.SetText(magazineSize.ToString());
    }

    public IEnumerator Shooting()
    {
        if (magazineSize > 0)
        {
            RaycastHit hit;
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit))
            {
                EnemyLife target = hit.collider.GetComponentInParent<EnemyLife>();

                if (target != null)
                {
                    if (target.isDead)
                    {
                        Destroy(target.gameObject);
                    }
                    else
                    {
                        target.Death();
                    }
                }
            }

            magazineSize--;
            //magazineSizeUI.SetText(magazineSize.ToString());

            glock17Idle.SetActive(false);
            glock17Firing.SetActive(true);

            glockShotAudio.PlayOneShot(fireClip);

            yield return new WaitForSeconds(fireRate);
            glock17Idle.SetActive(true);
            glock17Firing.SetActive(false);
            canFire = true;
        }
        else
        {
            magazineSizeUI.color = Color.red;
            glockShotAudio.PlayOneShot(emptyClip);

            yield return new WaitForSeconds(fireRate);
            magazineSizeUI.color = Color.white;
            canFire = true;
        }
    }
}
