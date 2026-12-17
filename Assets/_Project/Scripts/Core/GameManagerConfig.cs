using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameManagerConfig", menuName = "Scriptable Objects/GameManagerConfig")]
public class GameManagerConfig : ScriptableObject
{
    [Serializable]
    public class GhostInfo
    {
        public GhostType ghostType;
        public GameObject ghost;
    }

    public GameObject xrSimulator;
    public GameObject roomLoadingScreen;
    [Tooltip("Paneel voor gewonnen en game-over, met de knop Opnieuw (Prefabs/UI/EindScherm).")]
    public GameObject endScreen;
    [Tooltip("Alle instelbare getallen (Data/GameSettings). Zo kan elk script erbij via GameManager.config.settings.")]
    public GameSettings settings;

    [Header("Gedachtebel")]
    [Tooltip("Het plaatje in de gedachtebel als een spook op de spookval wacht (puzzel opgelost).")]
    public Sprite trapBubbleIcon;

    [Header("Geluiden (placeholders tot de echte er zijn)")]
    [Tooltip("Na elke vangst, samen met het bericht Gevangen!")]
    public AudioClip catchSound;
    [Tooltip("Bij het spook als het gevangen wordt en wegvliegt.")]
    public AudioClip suctionSound;
    [Tooltip("Bij de deur als hij van slot gaat (kamer leeg).")]
    public AudioClip doorUnlockSound;
    [Tooltip("Als je door een deur gaat.")]
    public AudioClip doorOpenSound;

    [Header("VFX (placeholders, in _Project/VFX/Prefabs)")]
    [Tooltip("V02: spoor achter een gevangen spook dat naar je borst vliegt.")]
    public GameObject suctionVfx;
    [Tooltip("V03: sterretjes rond het bericht Gevangen!")]
    public GameObject catchVfx;
    [Tooltip("V04: wolkje als een spook verschijnt of weer verdwijnt.")]
    public GameObject ghostPuffVfx;
    [Tooltip("V05 en V06: het zuigende zwart en de groene gloed op elke deur.")]
    public DoorVfx doorVfx;
    [Tooltip("V10: vonkjes bij een lamp die aangaat.")]
    public GameObject lampOnVfx;

    [Space(10)]
    [Header("Ghosts")]
    public List<GhostInfo> ghostInfo;

    [Space(10)]
    [Header("Configs")]
    public float roomSwitchingDur = .1f;
    [Tooltip("Hoe ver voor de camera het zwarte fade-scherm hangt, in meter. Een overlay-canvas zie je niet in de bril, daarom hangt het als vlak voor de camera.")]
    public float fadePlaneDistance = .3f;
}
