using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EncounterManager : MonoBehaviour
{
    [SerializeField] private float encounterTimer = 0;
    [SerializeField] private float encounterTimer2 = 0;
    [SerializeField] private float rbVelocity = 0;
    [SerializeField] private SceneTransition sceneTr;
    [SerializeField] private PlayerController player;

    [Header("ForceEncounter")]
    [SerializeField] private int failedEncountersCount;
    [SerializeField] private int maxFailedEncounters;

    Rigidbody rb;
    CharacterController cC;

    [SerializeField] private GameManagerSO gmSO;
    private void Awake()
    {
        player = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
        cC = GetComponent<CharacterController>();
    }

    void Start()
    {
        
    }

    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            sceneTr.FadeToScene("CombatScene");
        }
    }

    void Update()
    {
        rbVelocity = player.Input.magnitude;
        encounterTimer += Time.deltaTime;
        if (encounterTimer >= encounterTimer2)
        {
            if (Mathf.Abs(rbVelocity) > 0)
            {
                int random = Random.Range(0, 4);
                if (random == 0)
                {
                    //player.SaveMapLocation();
                    sceneTr.FadeToScene("CombatScene");
                }
                else
                {
                    failedEncountersCount++;
                }

                if (failedEncountersCount >= maxFailedEncounters)
                {
                    //player.SaveMapLocation();
                    sceneTr.FadeToScene("CombatScene");
                }
            }
            encounterTimer = 0;
        }
    }
}
