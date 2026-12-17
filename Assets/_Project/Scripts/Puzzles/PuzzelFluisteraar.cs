using UnityEngine;

// De Fluisteraar: een radio speelt muziek en overstemt zijn gefluister.
// De radio staat bij de start aan. Zet je hem uit, dan is de puzzel opgelost en wacht het spook op de val.
public class PuzzelFluisteraar: BasicGhostPuzzleKit
{
    [SerializeField] private GameObject radioPrehabs;

    private Radio radio;

    public override void OnCreate(RoomManager room)
    {
        // Een eigen spookplek voor de radio, en die plek uit de lijst halen,
        // zodat het volgende spook niet bovenop de radio komt.
        Transform spot = GameManager.GetRandomValueOutOfList<Transform>(room.allSpawnableLocation);
        if (spot == null) {Debug.LogError("no spot left"); return;}
        room.allSpawnableLocation.Remove(spot);

        // In de kamermap, zodat de radio mee uitgaat als je de kamer verlaat.
        GameObject radioObject = Instantiate(radioPrehabs, spot.position, spot.rotation, room.roomFolder.transform);
        radio = radioObject.GetComponent<Radio>();
        radio.Changed += OnRadioChanged;
    }

    void OnDestroy()
    {
        if (radio) radio.Changed -= OnRadioChanged;
    }

    // Alleen uitzetten telt. Weer aanzetten mag (dan speelt de muziek weer), maar doet niets met de puzzel.
    void OnRadioChanged(bool isOn)
    {
        if (isOn || GameManager.gameOver) return;
        Solve();
    }
}
