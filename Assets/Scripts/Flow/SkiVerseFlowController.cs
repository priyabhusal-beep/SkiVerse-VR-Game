using UnityEngine;

public class SkiVerseFlowController : MonoBehaviour
{
    [Header("Entry Screen References")]
    [SerializeField] private GameObject startGameScreen;
    [SerializeField] private GameObject welcomeScreen;
    [SerializeField] private GameObject view360Screen;
    [SerializeField] private GameObject levelSelectionScreen;
    [SerializeField] private GameObject instructorScreen;
    [SerializeField] private GameObject equipmentSelectionScreen;
    [SerializeField] private GameObject experienceSelectionScreen;
    [SerializeField] private GameObject finalGameEntryScreen;

    private GameObject currentScreen;

    private void Start()
    {
        GameSession.ResetSession();
        ShowStartScreen();
    }

    // Show only the selected screen
    private void ShowScreen(GameObject screen)
    {
        if (screen == null)
        {
            Debug.LogError("SkiVerse: A screen reference is missing!");
            return;
        }

        HideAllScreens();

        screen.SetActive(true);
        currentScreen = screen;

        Debug.Log("SkiVerse: Showing " + screen.name);
    }

    // Hide all entry screens
    private void HideAllScreens()
    {
        GameObject[] screens =
        {
            startGameScreen,
            welcomeScreen,
            view360Screen,
            levelSelectionScreen,
            instructorScreen,
            equipmentSelectionScreen,
            experienceSelectionScreen,
            finalGameEntryScreen
        };

        foreach (GameObject screen in screens)
        {
            if (screen != null)
            {
                screen.SetActive(false);
            }
        }
    }

    // 1. Start Game
    public void ShowStartScreen()
    {
        ShowScreen(startGameScreen);
    }

    // 2. Welcome to Kalinchowk
    public void StartWelcome()
    {
        ShowScreen(welcomeScreen);
    }

    // 3. 360 Degree View
    public void Open360View()
    {
        ShowScreen(view360Screen);
    }

    // 4. Level Selection
    public void OpenLevelSelection()
    {
        ShowScreen(levelSelectionScreen);
    }

    // 5. Instructor Assistance
    public void OpenInstructorSelection()
    {
        ShowScreen(instructorScreen);
    }

    // 6. Equipment Selection
    public void OpenEquipmentSelection()
    {
        ShowScreen(equipmentSelectionScreen);
    }

    // 7. Experience Selection
    public void OpenExperienceSelection()
    {
        ShowScreen(experienceSelectionScreen);
    }

    // 8. Final Game Entry
    public void OpenFinalGameEntry()
    {
        ShowScreen(finalGameEntryScreen);
    }

    // Return to previous screen (optional)
    public void GoBack()
    {
        if (currentScreen == welcomeScreen)
            ShowStartScreen();

        else if (currentScreen == view360Screen)
            StartWelcome();

        else if (currentScreen == levelSelectionScreen)
            Open360View();

        else if (currentScreen == instructorScreen)
            OpenLevelSelection();

        else if (currentScreen == equipmentSelectionScreen)
            OpenInstructorSelection();

        else if (currentScreen == experienceSelectionScreen)
            OpenEquipmentSelection();

        else if (currentScreen == finalGameEntryScreen)
            OpenExperienceSelection();
    }
}