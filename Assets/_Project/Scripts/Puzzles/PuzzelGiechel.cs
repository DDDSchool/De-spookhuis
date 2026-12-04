using System.Collections;
using TMPro;
using UnityEngine;

public class PuzzelGiechel: BasicGhostPuzzleKit
{
    [Tooltip("The Text where the amount of light on/off u need to do")] [SerializeField] private TextMeshProUGUI amountText;

    private RoomManager roomManager;
    private int amountOfLightRemaining;

    //configs
    private Vector2Int lightOnOff = new Vector2Int(3, 5); //(min, max)

    public override void OnCreate(RoomManager room)
    {
        roomManager = room;

        //rng amount of light on/off for the puzzle
        amountOfLightRemaining = UnityEngine.Random.Range(lightOnOff.x, lightOnOff.y);
        amountText.text = amountOfLightRemaining.ToString();
    }

    void Start()
    {
        StartCoroutine(WaitForLighting()); //disable when unload...
    }

    IEnumerator WaitForLighting()
    {
        while (amountOfLightRemaining != 0)
        {
            yield return new WaitUntil(() => !roomManager.lightState);
            yield return new WaitUntil(() => roomManager.lightState);
            amountOfLightRemaining -= 1;
        }

        Solve();
    }
}