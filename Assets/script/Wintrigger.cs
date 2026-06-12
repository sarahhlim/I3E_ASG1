using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class WinTrigger : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("The win screen panel to show when the player touches this cube.")]
    public GameObject winScreen;

    [Tooltip("Optional: freeze the player on win.")]
    public bool freezePlayer = true;

    private bool gameWon = false;

    void Start()
    {
        if (winScreen != null)
            winScreen.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !gameWon)
        {
            gameWon = true;
            ShowWinScreen();
        }
    }

    void ShowWinScreen()
    {
        if (winScreen != null)
            winScreen.SetActive(true);

        if (freezePlayer)
        {

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {

                CharacterController cc = player.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.isKinematic = true;
                }
            }
        }


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("[WinTrigger] You win!");
    }
}