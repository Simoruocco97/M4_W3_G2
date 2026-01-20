using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody rb;

    [Header("Movement Attributes")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float sprintSpeed = 2f;
    private float initialSpeed;
    private float multipledSpeed;
    private Vector3 dir;
    private float horizontal;
    private float vertical;

    [Header("Rotation Attributes")]
    [SerializeField] private float RotationSpeed = 720f;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        initialSpeed = speed;
        multipledSpeed = speed * sprintSpeed;
    }

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        dir = new Vector3(horizontal, 0f, vertical).normalized;

        SprintCheck();
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + dir * (speed * Time.deltaTime));

        if (dir != Vector3.zero) 
        {
            Quaternion rotTarget = Quaternion.LookRotation(dir);    //calcola il target della rotazione
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, rotTarget, RotationSpeed * Time.fixedDeltaTime));
        }
    }

    private void SprintCheck()
    {
        if (Input.GetButton("Fire3")) speed = multipledSpeed;
        if (Input.GetButtonUp("Fire3")) speed = initialSpeed;
    }
}