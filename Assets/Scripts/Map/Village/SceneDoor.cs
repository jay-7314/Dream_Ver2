using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneDoor : MonoBehaviour
{
    [SerializeField] string SceneName = "Stage1";
    [SerializeField] GameObject enterButton;
    bool inRange;

    private void Update()
    {
        if (!inRange) return;
        var kb = Keyboard.current;
        bool pressed = TouchInput.ConsumeInteract() || (kb != null && kb.eKey.wasPressedThisFrame);
        if(pressed) SceneManager.LoadScene(SceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = true;
        TouchInput.ConsumeInteract();
        enterButton.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = false;
        if (enterButton != null) enterButton.SetActive(false);
    }
}
