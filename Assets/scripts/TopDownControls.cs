using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class TopDownControls : MonoBehaviour
{
    [Header("Movement Settings")]
    public float movmentSpeed = 5f; // Movement speed of the player
    public bool cameraStableMovement = true; // This is to keep the W,A,S,D movement consistent with the camera angle 
    float startY;

    [Header("Aiming + Shooting Settings")]
    public Transform firePoint; // The point from which the projectile will be fired
    public GameObject prokectilePrefab; // The projectile prefab to instantiate
    public float fireCooldown = 0.7f; // This will be the Cooldown time between shots

    //Input system

    public PlayerInput playerInput;
    InputAction moveAction, pointAction, fireAction;
    Camera cam;
    float fireTimer;

    void Awake()
    {
        cam = Camera.main; // Cache the main camera
        startY = transform.position.y; // Cache the starting Y position to maintain it during movement

        if (playerInput == null)
        {

            playerInput = GetComponent<PlayerInput>();
            moveAction = playerInput.actions["Move"];
            pointAction = playerInput.actions["Point"];
            fireAction = playerInput.actions["Fire"];
        }

        if (!firePoint)
        {
            var go = new GameObject("FirePoint");
            go.transform.SetParent(transform);
            go.transform.localPosition = new UnityEngine.Vector3(0, 0, 1);
            firePoint = go.transform;
        }

    }

    void Update()
    {
        UnityEngine.Vector2 m = moveAction.ReadValue<UnityEngine.Vector2>();
        UnityEngine.Vector3 move;

        if (cameraStableMovement && cam)
        {
            UnityEngine.Vector3 forward = cam.transform.forward; forward.y = 0; forward.Normalize();
            UnityEngine.Vector3 right = cam.transform.right; right.y = 0; right.Normalize();
            move = (right * m.x + forward * m.y) * movmentSpeed * Time.deltaTime;

        }

        else
        {
            move = new UnityEngine.Vector3(m.x, 0, m.y) * movmentSpeed * Time.deltaTime;
        }

        transform.position += move;
        // Keep player on the ground plane

        var p = transform.position;
        p.y = startY;
        transform.position = p;

        // aim to the mouse

        UnityEngine.Vector2 point = pointAction.ReadValue<UnityEngine.Vector2>();
        if (cam)
        {
            Ray ray = cam.ScreenPointToRay(screen);
            //ground plane at y = startY
            Plane ground = new Plane(UnityEngine.Vector3.up, new UnityEngine.Vector3(0, startY, 0));
            if (ground.Raycast(ray, out float dist))
            {
                Unityengine.Vector3 hit = ray.GetPoint(dist);
                UnityEngine.Vector3 dir = hit - transform.position;
                dir.y = 0;
                if (dir.sqrMagnitude > 0.001f)
                    transform.rotation = UnityEngine.Quaternion.LookRotation(dir);

            }
            
        }

    }

    void Fire()
    {
        if (!projectilePrefab || !firePoint) return;
        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

    }




}