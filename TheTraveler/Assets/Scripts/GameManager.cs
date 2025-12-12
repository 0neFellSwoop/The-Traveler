using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;
public class GameManager : MonoBehaviour
{
    public int gameState; // 0=title, 1=playing, 2=pause, 3=cutscene, 4=options, 5=credits
    public GameObject Player;
    Player playerScript;
    public Transform playerPos;
    public bool pauseMenu;
    public Transform titlePointerPos;
    public GameObject titleScreen;
    public GameObject titlePointer;
    Vector3 titlePos;
    public int titleSelect;
    public GameObject pauseScreen;
    public GameObject pausePointer;
    public Transform pausePointerPos;
    Vector3 pausePos;
    public int pauseSelect;
    public Vector3 playerPauseOffset;
    public VideoPlayer cutscene;
    public GameObject optionsScreen;
    public GameObject creditsScreen;
    public float titleContinue;
    public float titleQuit;
    public float titleMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = Player.GetComponent<Player>();
        titlePos = titlePointer.transform.position;
        pausePos = pausePointer.transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        if (gameState == 0) // 0=title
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

        if (gameState == 2) // 2=pause
        {
            pauseScreen.SetActive(true);
            pausePointer.SetActive(true);
            Pause();
        }
        else
        {
            pauseScreen.SetActive(false);
            pausePointer.SetActive(false);
        }
        if (gameState == 3) // 3=cutscene
            Cutscene();
        if (gameState == 4) // 4=options
        {
            optionsScreen.SetActive(true);
            Options();
        }
        else
            optionsScreen.SetActive(false);
        if (gameState == 5) // 5=credits
        {
            creditsScreen.SetActive(true);
            Credits();
        }
        else
            creditsScreen.SetActive(false);
    }
    void Title() // moving Pointer in Title Screen
    {
        pauseMenu = false;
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
    void Pause() // moving Pointer in Pause Menu
    {
        pauseMenu = true;
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (pauseSelect != 3)
            {
                if (pauseSelect == 0)
                    pausePos.y = 0;
                else if (pauseSelect == 1)
                    pausePos.y = -0.32f;
                else
                    pausePos.y = -0.72f;
                pauseSelect++;
            }
            else
            {
                pausePos.y = 0.36f;
                pauseSelect = 0;
            }
        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (pauseSelect != 0)
            {
                if (pauseSelect == 1)
                    pausePos.y = 0.36f;
                else if (pauseSelect == 2)
                    pausePos.y = 0;
                else
                    pausePos.y = -0.32f;
                pauseSelect--;
            }
            else
            {
                pausePos.y = -0.72f;
                pauseSelect = 3;
            }
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.zKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            if (pauseSelect == 0) //resume
                gameState = 1;
            else if  (pauseSelect == 1) //options
                gameState = 4;
            else if   (pauseSelect == 2) //credits
                gameState = 5;
            else if   (pauseSelect == 3) //save+quit
                gameState = 0;
        }
        pausePointerPos.transform.position = pausePos + playerPos.transform.position + playerPauseOffset;
    }
    void Cutscene() // Plays Cutscene
    {
        GameObject camera = GameObject.Find("Main Camera");
        var videoPlayer = camera.GetComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        videoPlayer.renderMode = UnityEngine.Video.VideoRenderMode.CameraNearPlane;
        videoPlayer.loopPointReached += EndReached;
        videoPlayer.Play();
    }
    // After Cutscene Ends...
    void EndReached(UnityEngine.Video.VideoPlayer vp)
    {
        vp.Stop();
        pauseMenu = true;
        gameState = 4;
    }
    void Options()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (!pauseMenu)
                gameState = 0;
            else
                gameState = 2;
        }
    }
    void Credits()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (!pauseMenu)
                gameState = 0;
            else
                gameState = 2;
        }
    }
}