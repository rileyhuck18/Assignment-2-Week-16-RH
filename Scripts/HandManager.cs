using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using DG.Tweening;

public class HandManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int maxHandSize = 10;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private Transform spawnPoint;

    [Header("Animation")]
    [SerializeField] private float moveDuration = 0.25f;

    private List<GameObject> handCards = new List<GameObject>();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) DrawCard();
    }

    private void DrawCard()
    {
        // Fixed the extra dot after .Count
        if (handCards.Count >= maxHandSize) return;

        GameObject g = Instantiate(cardPrefab, spawnPoint.position, spawnPoint.rotation);
        handCards.Add(g);
        UpdateCardPositions();
    }

    // Fixed the space in the method name
    private void UpdateCardPositions()
    {
        if (handCards.Count == 0) return;

        // Using a dynamic spacing so cards are centered on the spline
        float cardSpacing = 1f / maxHandSize;
        float firstCardPosition = 0.5f - (handCards.Count - 1) * cardSpacing / 2f;

        Spline spline = splineContainer.Spline;

        for (int i = 0; i < handCards.Count; i++)
        {
            float p = firstCardPosition + (i * cardSpacing);
            
            // Get position and vectors from spline
            Vector3 splinePosition = (Vector3)spline.EvaluatePosition(p);
            Vector3 forward = (Vector3)spline.EvaluateTangent(p);
            Vector3 up = (Vector3)spline.EvaluateUpVector(p); // Fixed method name

            // Calculate rotation: Looking forward along the spline, keeping the card upright
            Quaternion rotation = Quaternion.LookRotation(forward, up);

            // Animate using DOTween
            handCards[i].transform.DOMove(splinePosition, moveDuration);
            // Fixed the index 'I' to 'i' and used DORotate
            handCards[i].transform.DORotateQuaternion(rotation, moveDuration);
        }
    }
}