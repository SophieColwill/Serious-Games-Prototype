using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[RequireComponent (typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    Rigidbody2D controller;
    [SerializeField] Transform cam;

    [Header("Move")]
    [SerializeField] float MoveSpeed = 5;

    [Header("Vaping")]
    [SerializeField] int CurrentIntensity = 0;
    [SerializeField] int MaxIntensity = 15;
    [SerializeField] float CurrentWithdrawlValue = 0;
    [SerializeField] float MaxWithdrawlValue = 100f;
    [SerializeField] float WithdrawlGraceValue = 75f;
    [SerializeField] Color WithdrawlVignetteColor = Color.white;
    [SerializeField] RawImage WithdrawlVignette;

    [Header("Side Effect: Coughing")]
    [SerializeField] Vector2 CoughingRandomTime;
    [SerializeField] float CoughingTimer = 0;
    [SerializeField] AudioSource CoughingAudioSource;

    [Header("Interact")]
    [SerializeField] float InteractRadius = 1.5f;
    [SerializeField] LayerMask InteractMask;
    Interactable closestInteractable = null;
    [SerializeField] TMP_Text InteractDetailBox;
    public static List<string> InteractionStrings = new List<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        HandleVapingLogic();

        if (Input.GetKeyDown(KeyCode.V))
        {
            Vape();
        }

        InteractDetailBox.text = "";

        if (InteractionStrings.Count != 0)
        {
            for (int i = 0; i < InteractionStrings.Count; i++)
            {
                InteractDetailBox.text += InteractionStrings[i];
                if (i != InteractionStrings.Count - 1)
                {
                    InteractDetailBox.text += "\n";
                }
            }
        }
    }

    public static void AddInteractionText(string text)
    {
        if (InteractionStrings.Count == 5)
        {
            InteractionStrings.RemoveAt(0);
        }

        InteractionStrings.Add(text);
    }

    private void LateUpdate()
    {
        if (controller.linearVelocity.magnitude > 0.1f)
        {
            FindInteractable();
        }

        if (closestInteractable != null)
        {
            closestInteractable.InteractionIdentifier.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                closestInteractable.Interact();
            }
        }
        
    }

    private void Move()
    {
        //Walk
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        controller.linearVelocity = new Vector2(moveX, moveY) * MoveSpeed;
    }

    private void HandleVapingLogic()
    {
        if (CurrentIntensity >= 3)
        {
            if (CurrentWithdrawlValue > 0)
            {
                CurrentWithdrawlValue -= Time.deltaTime * (CurrentIntensity - 2);
            }

            if (CurrentWithdrawlValue < WithdrawlGraceValue)
            {
                float IntensityMagnitude = (WithdrawlGraceValue - CurrentWithdrawlValue) / WithdrawlGraceValue;

                //Screen Shake
                float CamPosX = (Random.Range(0f,1f) * IntensityMagnitude);
                float CamPosY = (Random.Range(0f, 1f) * IntensityMagnitude);
                cam.transform.position = new Vector3(CamPosX, CamPosY, -10);

                WithdrawlVignette.color = new Color(WithdrawlVignetteColor.r, WithdrawlVignetteColor.g, WithdrawlVignetteColor.b, IntensityMagnitude);
            }
            else
            {
                //cam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
                WithdrawlVignette.color = new Color(WithdrawlVignetteColor.r, WithdrawlVignetteColor.g, WithdrawlVignetteColor.b, 0);
            }

            //Coughing
            CoughingTimer -= Time.deltaTime;

            if (CoughingTimer <= 0)
            {
                CoughingTimer = Random.Range(CoughingRandomTime.x, CoughingRandomTime.y);
                Debug.Log("Cough Cough");
                CoughingAudioSource.Play();
            }
        }
    }

    public void Vape()
    {
        if (CurrentIntensity < MaxIntensity)
        {
            CurrentIntensity++;
        }

        if (CurrentIntensity == 3)
        {
            CoughingTimer = Random.Range(CoughingRandomTime.x, CoughingRandomTime.y);
        }

        if (CurrentIntensity >= 3)
        {
            CurrentWithdrawlValue = MaxWithdrawlValue;
        }
    }

    void FindInteractable()
    {
        Collider2D[] InteractablesInRange = Physics2D.OverlapCircleAll(transform.position, InteractRadius, InteractMask);

        if (InteractablesInRange.Length == 1)
        {
            closestInteractable = InteractablesInRange[0].GetComponent<Interactable>();
        }
        else if (InteractablesInRange.Length > 1)
        {
            int indexValue = 0;
            float Distance = 0;

            for (int i = 0; i < InteractablesInRange.Length; i++)
            {
                if (i == 0)
                {
                    Distance = Vector2.Distance(InteractablesInRange[i].transform.position, transform.position);
                }
                else
                {
                    float NewDistance = Vector2.Distance(InteractablesInRange[i].transform.position, transform.position);

                    if (Distance > NewDistance)
                    {
                        indexValue = i;
                        Distance = NewDistance;
                    }
                }
            }

            closestInteractable = InteractablesInRange[indexValue].GetComponent<Interactable>();
        }
        else
        {
            closestInteractable = null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, InteractRadius);
    }
}
