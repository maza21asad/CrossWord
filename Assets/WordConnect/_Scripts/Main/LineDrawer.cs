using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LineDrawer : MonoBehaviour {

    public static event Action OnCheckAnswer, OnLineConnect;
    public List<Vector3> letterPositions = new List<Vector3>();
    public List<GameObject> letterPrefabs = new List<GameObject>();
    public List<int> currentIndexes = new List<int>();
    public List<Vector3> points = new List<Vector3>();
    public List<Vector3> positions = new List<Vector3>();
    public TextPreview textPreview;
    public TextPreveiwerNew textPreviewNew;

    private LineRenderer lineRenderer;
    private Vector3 mousePoint;
    public static LineDrawer instance;
    public bool isAnswerShownCompleted;
    public GameObject swapButton;
    public GameObject circleAtLinePoint;
    public Transform parentPoint;

    public GameObject clone;
    public bool isMouseUp;

    public Sprite letterSprite;

    private bool isDragging, isCircleCreated;
    private float RADIUS = 0.35f;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.sortingLayerName = "MyLineRenderer";

        foreach (var prefab in letterPrefabs)
        {
            prefab.SetActive(false);
        }

    }

    //private void Update()
    //{
    //    if (DialogController.instance.IsDialogShowing()) return;
    //  //  if (SocialRegion.instance.isShowing) return;

    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        textPreview.SetText("");
    //        textPreview.FadeIn();

    //    }

    //    if (Input.GetMouseButton(0))
    //    {
    //        isDragging = true;
    //        textPreview.SetActive(true);

    //        mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    //        mousePoint.z = 90;

    //        int nearest = GetNearestPosition(mousePoint, letterPositions);
    //        Vector3 letterPosition = letterPositions[nearest];

    //        if (!isCircleCreated)
    //        {
    //            clone = Instantiate(circleAtLinePoint, letterPosition, Quaternion.identity, parentPoint);

    //            if (isMouseUp && !isDragging)
    //            {
    //                Destroy(clone, 1f);
    //            }
    //        }



    //        if (Vector3.Distance(letterPosition, mousePoint) < RADIUS)
    //        {
    //            if (currentIndexes.Count >= 2 && currentIndexes[currentIndexes.Count - 2] == nearest)
    //            {
    //                currentIndexes.RemoveAt(currentIndexes.Count - 1);
    //                textPreview.SetIndexes(currentIndexes);
    //            }
    //            else if (!currentIndexes.Contains(nearest))
    //            {
    //                currentIndexes.Add(nearest);
    //                textPreview.SetIndexes(currentIndexes);

    //                ActivateLetterImage(nearest);
    //                OnLineConnect?.Invoke();
    //            }
    //        }

    //        BuildPoints();
    //    }
    //    else if (Input.GetMouseButtonUp(0))
    //    {
    //        isDragging = false;
    //        currentIndexes.Clear();
    //        lineRenderer.positionCount = 0;
    //        swapButton.SetActive(true);
    //        OnCheckAnswer?.Invoke();

    //       //WordRegion.instance.CheckAnswer(textPreview.GetText());
    //       isMouseUp = true;
    //        //isCircleCreated = true;
    //        //Destroy(clone);
    //    }

    //    if (points.Count >= 2 && isDragging)
    //    {
    //        //positions = iTween.GetSmoothPoints(points.ToArray(), 8);
    //        lineRenderer.positionCount = points.Count;
    //        lineRenderer.SetPositions(points.ToArray());
    //    }
    //}



    private void Update()
    {
        if (DialogController.instance.IsDialogShowing()) return;

        if (LevelManager.instance.isLevelCompleted) return;

        if (Input.GetMouseButtonDown(0))
        {
            textPreview.SetText("");
            textPreviewNew.ClearPreview();
            textPreview.FadeIn();
            DeactivateLetterImages();
        }

        if (Input.GetMouseButton(0))
        {
            isDragging = true;
            textPreview.SetActive(true);
            //textPreviewNew.SetActive(true);

            mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePoint.z = 90;

            int nearest = GetNearestPosition(mousePoint, letterPositions);
            Vector3 letterPosition = letterPositions[nearest];

            if (Vector3.Distance(letterPosition, mousePoint) < RADIUS)
            {
                if (currentIndexes.Count >= 2 && currentIndexes[currentIndexes.Count - 2] == nearest)
                {
                    currentIndexes.RemoveAt(currentIndexes.Count - 1);
                    textPreviewNew.RemoveLastPreviewLetter();
                    textPreview.SetIndexes(currentIndexes);
                }
                else if (!currentIndexes.Contains(nearest))
                {
                    currentIndexes.Add(nearest);
                    textPreview.SetIndexes(currentIndexes);

                    letterSprite = Pan.instance.letterTexts[nearest]
                                         .transform.GetChild(1)
                                         .GetComponent<Image>()
                                         .sprite;

                    textPreviewNew.AddPreviewLetter(letterSprite);

                    ActivateLetterImage(nearest);
                    OnLineConnect?.Invoke();
                }
            }

            BuildPoints();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            currentIndexes.Clear();
            textPreviewNew.ClearPreview();
            lineRenderer.positionCount = 0;
            swapButton.SetActive(true);
            isMouseUp = true;
            DeactivateLetterImages();
            OnCheckAnswer?.Invoke();




        }

        if (points.Count >= 2 && isDragging)
        {
            lineRenderer.positionCount = points.Count;
            lineRenderer.SetPositions(points.ToArray());
            //textPreviewNew.ClearPreview();
        }
    }

    private void ActivateLetterImage(int index)
    {
        if (index >= 0 && index < Pan.instance.letterTexts.Count)
        {
            var highlight = Pan.instance.letterTexts[index].transform.GetChild(0).gameObject;
            highlight.SetActive(true);
        }
    }

    private void DeactivateLetterImages()
    {
        foreach (var prefab in Pan.instance.letterTexts)
        {
            var highlight = prefab.transform.GetChild(0).gameObject;
            highlight.SetActive(false);
        }
    }

    private int GetNearestPosition(Vector3 point, List<Vector3> letters)
    {
        float min = float.MaxValue;
        int index = -1;
        for (int i = 0; i < letters.Count; i++)
        {
            float distant = Vector3.Distance(point, letters[i]);
            if (distant < min)
            {
                min = distant;
                index = i;
            }
        }
        return index;
    }

    private void BuildPoints()
    {
        points.Clear();
        foreach (var i in currentIndexes) points.Add(letterPositions[i]);

        if (currentIndexes.Count == 1 || points.Count >= 1 && Vector3.Distance(mousePoint, points[points.Count - 1]) >= RADIUS)
        {
            points.Add(mousePoint);
        }
    }


    //private void ActivateLetterImage(int index)
    //{
    //    if (index >= 0 && index < letterPrefabs.Count)
    //    {
    //        letterPrefabs[index].SetActive(true); // Activate the corresponding letter's image prefab
    //    }
    //}

    //private void DeactivateLetterImages()
    //{
    //    foreach (var prefab in letterPrefabs)
    //    {
    //        prefab.SetActive(false);
    //    }
    //}
}
