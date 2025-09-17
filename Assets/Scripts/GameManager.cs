using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public CinemachineCamera camera;
    
    public GameObject playerPrefab;
    public GameObject meteorPrefab;
    public GameObject bigMeteorPrefab;
    public GameObject orbiterPrefab;
    public bool gameOver = false;

    public int meteorCount = 0;

    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }
        
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        SetupPlayerAndCamera();

        InvokeRepeating(nameof(SpawnMeteorOrOrbiter), 1f, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        HandleSpawnStopOnGameEnd();

        CheckSceneReset();

        TrySpawnBigMeteor();
    }

    void SpawnMeteorOrOrbiter()
    {
        int coinFlipSpawnOrbiter = Random.Range(0, 2);
        GameObject prefabToSpawn = coinFlipSpawnOrbiter == 0 ? meteorPrefab : orbiterPrefab;
        SpawnObjectAtSetSpawnPosition(prefabToSpawn);
    }

    void BigMeteor()
    {
        meteorCount = 0;
        impulseSource.GenerateImpulse();
        SpawnObjectAtSetSpawnPosition(bigMeteorPrefab);
    }

    private void SpawnObjectAtSetSpawnPosition(GameObject obj)
    {
        Instantiate(obj, new Vector3(Random.Range(-8, 8), 7.5f, 0), Quaternion.identity);
    }

    private void TrySpawnBigMeteor()
    {
        if (meteorCount == 5)
        {
            BigMeteor();
        }
    }

    private void CheckSceneReset()
    {
        if (InputHandler.Instance.ResetPressed && gameOver)
        {
            SceneManager.LoadScene("Week5Lab");
        }
    }

    private void HandleSpawnStopOnGameEnd()
    {
        if (gameOver)
        {
            CancelInvoke();
        }
    }

    private void SetupPlayerAndCamera()
    {
        GameObject player = Instantiate(playerPrefab, transform.position, Quaternion.identity);

        camera.Follow = player.transform;
        impulseSource = player.GetComponent<CinemachineImpulseSource>();
    }
}
