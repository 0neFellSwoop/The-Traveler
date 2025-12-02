using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public int gameState; // 0=title, 1=playing, 2=pause, 3=cutscene, 4=options, 5=credits
    public Transform titlePointer;
    public int titleSelect;
    public float titleContinue = 0.16f;
    public float titleQuit = -0.96f;
    public float titleMove = 0.32f;
    float titlePosY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        titlePosY = titlePointer.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == 0)
            Title();
    }

    void Title()
    {
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (titleSelect != 4)
            {
                titlePosY -= titleMove;
                titleSelect++;
            }
            else
            {
                titlePosY = titleContinue;
                titleSelect = 0;
            }
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (titleSelect != 0)
            {
                titlePosY += titleMove;
                titleSelect--;
            }
            else
            {
                titlePosY = titleQuit;
                titleSelect = 4;
            }
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.zKey.wasPressedThisFrame)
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
        titlePointer.transform.position = new Vector3(titlePointer.transform.position.x, titlePosY, titlePointer.transform.position.z);
    }
}
