using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneDoor : MonoBehaviour
{
    [SerializeField] string SceneName = "Stage1";
    [SerializeField] GameObject enterButton;
    [SerializeField] float summonDelay = 0.3f;
    bool inRange;
    bool entering;
    Collider2D playerCol;

    void Awake()
    {
        if (enterButton != null) enterButton.SetActive(false);
    }

    void Update()
    {
        if (!inRange || entering) return;
        var kb = Keyboard.current;
        bool pressed = TouchInput.ConsumeEnter() || (kb != null && kb.wKey.wasPressedThisFrame);
        if (pressed) StartCoroutine(EnterRoutine());
    }

    IEnumerator EnterRoutine()
    {
        entering = true;
        if (enterButton != null) enterButton.SetActive(false);

        if (playerCol != null)
        {
            playerCol.GetComponent<PlayerController>().enabled = false;
            var rb = playerCol.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
            var anim = playerCol.GetComponent<Animator>();
            if (anim != null) anim.SetBool("isMoving", false);
        }

        yield return new WaitForSeconds(summonDelay);
        SceneManager.LoadScene(SceneName);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = true;
        playerCol = other;
        TouchInput.ConsumeEnter();
        if (!entering && enterButton != null) enterButton.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = false;
        if (enterButton != null) enterButton.SetActive(false);
    }
}