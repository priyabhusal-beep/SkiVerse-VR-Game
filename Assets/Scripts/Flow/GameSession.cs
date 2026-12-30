using UnityEngine;

public enum SkiLevel
{
    Beginner,
    Intermediate
}

public enum SkiEquipment
{
    Standard,
    Adaptive
}

public enum SkiExperience
{
    SnowExplorer,
    PeakAdventure
}

public static class GameSession
{
    // Player selections
    public static SkiLevel SelectedLevel = SkiLevel.Beginner;

    public static bool InstructorEnabled = false;

    public static SkiEquipment SelectedEquipment = SkiEquipment.Standard;

    public static SkiExperience SelectedExperience = SkiExperience.SnowExplorer;

    // Track whether player has completed the entry flow
    public static bool IsGameReady = false;

    // Reset all selections to their default values
    public static void ResetSession()
    {
        SelectedLevel = SkiLevel.Beginner;
        InstructorEnabled = false;
        SelectedEquipment = SkiEquipment.Standard;
        SelectedExperience = SkiExperience.SnowExplorer;
        IsGameReady = false;

        Debug.Log("SkiVerse session reset.");
    }

    // Mark the entry flow as completed
    public static void CompleteSession()
    {
        IsGameReady = true;

        Debug.Log("SkiVerse session completed!");
        Debug.Log("Level: " + SelectedLevel);
        Debug.Log("Instructor: " + InstructorEnabled);
        Debug.Log("Equipment: " + SelectedEquipment);
        Debug.Log("Experience: " + SelectedExperience);
    }
}