using System.Collections;
using UnityEngine;

public class PuzzelGiechel: BasicGhostPuzzleKit
{
    private RoomManager roomManager;

    public override void OnCreate(RoomManager room)
    {
        roomManager = room;
    }

    void Start()
    {
        StartCoroutine(WaitForLighting()); //disable when unload...
    }

    IEnumerator WaitForLighting()
    {
        yield return new WaitUntil(() => roomManager.lightState);

        Solve();
    }
}
