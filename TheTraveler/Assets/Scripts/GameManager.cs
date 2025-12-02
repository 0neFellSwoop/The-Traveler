using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public int gameState; // 0=title, 1=playing, 2=pause, 3=cutscene, 4=options, 5=credits
    public Transform titlePointerPos;
    public GameObject titleScreen;
    public GameObject titlePointer;
    public int titleSelect;
    public float titleContinue;
    public float titleQuit;
    public float titleMove = 0.32f;
    Vector3 titlePos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        titlePos = titlePointerPos.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == 0)
        {
            titleScreen.SetActive(true);
            titlePointer.SetActive(true);
            Title();
        }
        else
        {
            titleScreen.SetActive(false);
            titlePointer.SetActive(false);
        }
    }

    void Title()
    {
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (titleSelect != 4)
            {
                titlePos.y -= titleMove;
                titleSelect++;
            }
            else
            {
                titlePos.y = titleContinue;
                titleSelect = 0;
            }
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (titleSelect != 0)
            {
                titlePos.y += titleMove;
                titleSelect--;
            }
            else
            {
                titlePos.y = titleQuit;
                titleSelect = 4;
            }
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.zKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            if (titleSelect == 0) //continue
                gameState = 1;
            else if  (titleSelect == 1) //new game
                gameState = 3;
            else if   (titleSelect == 2) //options
                gameState = 4;
            else if   (titleSelect == 3) //credits
                gameState = 5;
            else if    (titleSelect == 4) //quit
                Application.Quit();
        }
        titlePointerPos.transform.position = titlePos;
    }
}
