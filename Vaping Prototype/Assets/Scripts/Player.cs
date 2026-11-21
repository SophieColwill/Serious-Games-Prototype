using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
                float CamPosX = transform.position.x + (Random.Range(0f,1f) * IntensityMagnitude);
                float CamPosY = transform.position.y + (Random.Range(0f, 1f) * IntensityMagnitude);
                cam.transform.position = new Vector3(CamPosX, CamPosY, -10);

                WithdrawlVignette.color = new Color(WithdrawlVignetteColor.r, WithdrawlVignetteColor.g, WithdrawlVignetteColor.b, IntensityMagnitude);
            }
            else
            {
                cam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
                WithdrawlVignette.color = new Color(WithdrawlVignetteColor.r, WithdrawlVignetteColor.g, WithdrawlVignetteColor.b, 0);
            }
        }
    }

    public void Vape()
    {
        if (CurrentIntensity < MaxIntensity)
        {
            CurrentIntensity++;
        }

        if (CurrentIntensity >= 3)
        {
            CurrentWithdrawlValue = MaxWithdrawlValue;
        }
    }
}
