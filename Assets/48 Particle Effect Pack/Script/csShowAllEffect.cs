
using UnityEngine;
using UnityEngine.UI;

public class csShowAllEffect : MonoBehaviour
{
    public string[] EffectNames;
    public string[] Effect2Names;
    public Transform[] Effect;
    public Text Text1;

    private int i = 0;

    void Start()
    {
        if (EffectNames == null || Effect == null ||
            EffectNames.Length == 0 || Effect.Length == 0)
        {
            Debug.LogError("EffectNames or Effect array is empty!");
            return;
        }

        if (EffectNames.Length != Effect.Length)
        {
            Debug.LogError("EffectNames and Effect arrays must have the same size!");
            return;
        }

        ShowCurrentEffect();
    }

    void Update()
    {
        if (EffectNames == null || Effect.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.Z))
        {
            i--;

            if (i < 0)
                i = Effect.Length - 1;

            ShowCurrentEffect();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            i++;

            if (i >= Effect.Length)
                i = 0;

            ShowCurrentEffect();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            ShowCurrentEffect();
        }
    }

    void ShowCurrentEffect()
    {
        if (Text1 != null)
        {
            Text1.text = (i + 1) + ":" + EffectNames[i];
        }

        bool isEffect2 = false;

        if (Effect2Names != null)
        {
            foreach (string effectName in Effect2Names)
            {
                if (EffectNames[i] == effectName)
                {
                    isEffect2 = true;
                    break;
                }
            }
        }

        Vector3 spawnPosition = isEffect2
            ? new Vector3(0, 0.01f, 0)
            : new Vector3(0, 5, 0);

        Instantiate(Effect[i], spawnPosition, Quaternion.identity);
    }
}
