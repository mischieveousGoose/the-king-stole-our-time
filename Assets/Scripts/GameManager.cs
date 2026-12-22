using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public event Action OnReset;
    public Action OnEnemyKilled;

    bool completedTutorial = false;
    public RunData runData;

    public Character character;

    public Area[] areas;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    void Update()
    {
        if (runData != null)
            runData.levelTimer += Time.deltaTime;
    }


    public void ChooseCharacter(Character character)
    {
        this.character = character;
        if (completedTutorial)
        {
            Retry();
        }
        else
        {
            RetryTutorial();
        }
    }


    public void Retry()
    {
        StatsManager.Instance.ResetStats();
        InventoryManager.Instance.primaryWeapon = character.primaryWeapon;
        InventoryManager.Instance.secondaryWeapon = character.secondaryWeapon;
        OnReset?.Invoke();
        runData = new RunData(StatsManager.Instance.curStats.maxTime);
        SceneTransitions.Instance.TransitionToScene(areas[runData.area].levelScene);
    }

    public void RetryTutorial()
    {
        InventoryManager.Instance.primaryWeapon = character.primaryWeapon;
        InventoryManager.Instance.secondaryWeapon = character.secondaryWeapon;
        StatsManager.Instance.ResetStats();
        OnReset?.Invoke();
        runData = new RunData(StatsManager.Instance.curStats.maxTime);
        SceneTransitions.Instance.TransitionToScene("Tutorial");
    }

    public void ContinueFromRoadmap(NodeType nodeType)
    {
        Roadmap roadmap = FindFirstObjectByType<Roadmap>();
        runData.rootNode = roadmap.rootNode;
        runData.currentNode = roadmap.currentNode;
        runData.level++;
        runData.levelTimer = 0;

        switch (nodeType)
        {
            case NodeType.Level:
                SceneTransitions.Instance.TransitionToScene(areas[runData.area].levelScene);
                break;
            case NodeType.Shop:
                SceneTransitions.Instance.TransitionToScene("Shop");
                break;
            case NodeType.CombatEncounter:
                SceneTransitions.Instance.TransitionToScene(areas[runData.area].combatEncounterScene);
                break;
            case NodeType.Boss:
                SceneTransitions.Instance.TransitionToScene(areas[runData.area].bossScene);
                break;
            case NodeType.NPCEncounter:
                SceneTransitions.Instance.TransitionToScene("NPCEncounter");
                break;
        }

    }

    public void Play()
    {
        SceneTransitions.Instance.TransitionToScene("CharacterSelect");
    }

    public void CompleteBoss()
    {
        runData.area++;
        runData.level = 1;
        runData.levelTimer = 0;

        runData.rootNode = null;
        runData.currentNode = null;

        SceneTransitions.Instance.TransitionToScene(areas[runData.area].levelScene);
    }

    public void ContinueFromShop()
    {
        ShopManager shopManager = FindFirstObjectByType<ShopManager>();

        Time.timeScale = 1;
        SceneTransitions.Instance.TransitionToScene("Roadmap");
    }

    public void ContinueFromLevel(float timeReward = 0f)
    {
        if (SceneManager.GetActiveScene().name == "Tutorial")
        {
            completedTutorial = true;
            Retry();
            return;
        }

        Player player = FindFirstObjectByType<Player>();

        List<IOnRoundEnd> items = InventoryManager.Instance.GetInterfaceList<IOnRoundEnd>();
        foreach (IOnRoundEnd item in items)
        {
            item.OnRoundEnd(player);
        }

        runData.time = player.GetTime() + timeReward;
        Time.timeScale = 1;
        SceneTransitions.Instance.TransitionToScene("Roadmap");
    }

    public void Menu()
    {
        OnReset?.Invoke();
        runData = new RunData(StatsManager.Instance.curStats.maxTime);

        SceneTransitions.Instance.TransitionToScene("Menu");
    }


}

[Serializable]
public struct Area
{
    public string name;
    public string levelScene;
    public string bossScene;
    public string combatEncounterScene;

    public Area(string name, string levelScene, string bossScene, string combatEncounterScene)
    {
        this.name = name;
        this.levelScene = levelScene;
        this.bossScene = bossScene;
        this.combatEncounterScene = combatEncounterScene;
    }
}
