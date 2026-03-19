using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StickShift : MonoBehaviour
{
    [SerializeField] Sprite[] arrowSprites;
    [SerializeField] Sprite[] stickSprites;
    [SerializeField] Image stickImage;

    public GameObject uiRoot;
    public Transform arrowContainer;
    public GameObject arrowPrefab;

    [Header("Settings")]
    public int sequenceLength = 4;

    private List<int> sequence = new();
    private List<Image> spawnedArrows = new();
    private int currentIndex;
    private bool active;

    public CarController carController;

    void Start()
    {
        GenerateNewSequence();

        stickImage.sprite = stickSprites[0];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            stickImage.sprite = stickSprites[0];
            CheckInput(2);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            stickImage.sprite = stickSprites[1];
            CheckInput(0);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            stickImage.sprite = stickSprites[2];
            CheckInput(1);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            stickImage.sprite = stickSprites[3];
            CheckInput(3);
        } 
    }

    private void GenerateNewSequence()
    {
        ClearUI();

        sequence.Clear();
        currentIndex = 0;
        active = true;

        uiRoot.SetActive(true);

        for (int i = 0; i < sequenceLength; i++)
        {
            int dir = Random.Range(0, 4);
            sequence.Add(dir);

            GameObject obj = Instantiate(arrowPrefab, arrowContainer);
            Image img = obj.GetComponent<Image>();
            img.sprite = arrowSprites[dir];
            spawnedArrows.Add(img);
        }
    }

    private void CheckInput(int input)
    {
        if (!active) return;

        if (input == sequence[currentIndex])
        {
            spawnedArrows[currentIndex].color = Color.green;
            currentIndex++;

            if (currentIndex >= sequence.Count)
            {
                active = false;
                carController.ActivateComboBoost();
                StartCoroutine(WinRoutine());
            }
        }
        else
        {
            StartCoroutine(FailRoutine());
        }
    }

    private IEnumerator FailRoutine()
    {
        active = false;

        foreach (var img in spawnedArrows)
            img.color = Color.red;

        yield return new WaitForSeconds(1f);

        GenerateNewSequence();
    }

    private IEnumerator WinRoutine()
    {
        yield return new WaitForSeconds(1f);

        GenerateNewSequence();
    }

    private void ClearUI()
    {
        foreach (Transform child in arrowContainer)
            Destroy(child.gameObject);

        spawnedArrows.Clear();
    }
}

