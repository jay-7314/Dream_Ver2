using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneDoor : MonoBehaviour
{
    [SerializeField] string SceneName = "Stage1";
    [SerializeField] GameObject enterButton;
    [SerializeField] GameObject summonPrefab;
    [SerializeField] float summonDelay = 1.2f;
    bool inRange;
    bool entering;
    Collider2D playerCol;

    private void Update()
    {
        if (!inRange || entering) return;
        var kb = Keyboard.current;
        bool pressed = TouchInput.ConsumeInteract() || (kb != null && kb.eKey.wasPressedThisFrame);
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

        if (summonPrefab != null && playerCol != null)
        {
            Vector3 pos = new Vector3(playerCol.bounds.center.x, playerCol.bounds.min.y, 0f);
            Instantiate(summonPrefab, pos, Quaternion.identity);
        }

        yield return new WaitForSeconds(summonDelay);
        SceneManager.LoadScene(SceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = true;
        playerCol = other;
        TouchInput.ConsumeInteract();
        if (!entering) enterButton.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = false;
        if (enterButton != null) enterButton.SetActive(false);
    }
}