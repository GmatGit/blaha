using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHp : MonoBehaviour
{
    public Slider moneyBar;
    public Canvas canvas;
    public AudioSource deathAudio;
    public AudioClip deathSound;
    public AudioClip damageSound;
    private PlayerShooting shooting;
    public float maxhp = 3f;
    public float deathTime = 3f;
    public float currentHp;
    private CapsuleCollider capsuleCollider;
    private Rigidbody rb;

    void Start()
    {
        moneyBar.maxValue = maxhp;
        currentHp = maxhp;
        moneyBar.value = currentHp;

        capsuleCollider = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        shooting = GetComponent<PlayerShooting>();
    }

    public void TakeDamage(float damage)
    {
        currentHp -= damage;


        if (currentHp <= 0)
        {
            moneyBar.value = 0;
            StartCoroutine(Death());
        } else
        {
            deathAudio.PlayOneShot(deathAudio.clip);
            moneyBar.value = currentHp;
        }
    }

    private IEnumerator Death()
    {
        shooting.glockShotAudio.clip = null;
        shooting.canFire = false;
        deathAudio.clip = deathSound;
        deathAudio.PlayOneShot(deathAudio.clip);
        Destroy(canvas);
        capsuleCollider.enabled = true;
        rb.AddForce(1, 0, 0, ForceMode.Impulse);

        yield return new WaitForSeconds(deathTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
