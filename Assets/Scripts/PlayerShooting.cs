using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bullet;
    private PlayerData data;
    private float bulletDamage;
    private float bulletSpeed;
    private float fireRate;
    private float fireRateTimer;
    private float bulletSize;
    private float bulletRange;
    private int bulletCount;
    private float bulletAccuracy;
    private bool isShooting;
    private GameObject bulletVisualMesh;
    private int enemyDetectionRadius;
    private PlayerData playerData;
    private PauseManager pauseManager;
    private SoundManager soundManager;
    private int isAutoFiring = -1;
    [SerializeField] private float lockOnRange;
    [SerializeField] private float lockOnRangeZ;
    [SerializeField] private bool hasToggleInput;
    [SerializeField] private SoundEffectScriptableObject shootSound;
    

    void Start()
    {
        PlayerData.WeaponType shooter = PlayerData.WeaponType.Shooter;
        playerData = FindAnyObjectByType<PlayerData>().GetComponent<PlayerData>();
        playerData.addWeapon(shooter);
        playerData = GetComponent<PlayerData>();
        pauseManager = FindAnyObjectByType<PauseManager>();
        soundManager = FindAnyObjectByType<SoundManager>();
    }
    void Update()
    {
        if (hasToggleInput)
        {
            if (ToggleInput())
            {
                FireGuns();
            }
        }
        else
        {
            if (!UpgradeManager.isWaitingForUpgradeChoice)
            {
                    if (Input.GetMouseButtonDown(0) | Input.GetKeyDown(KeyCode.E))
                {
                    for(int i = 0; i < playerData.equippedWeapons.Count; i++)
                    {
                        playerData.equippedWeapons[i].ResetTimer();
                    }
                }
                if (Input.GetMouseButton(0) | isAutoFiring == 1)
                {
                    FireGuns();
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            isAutoFiring *= -1;
        }
    }



    void MouseLook()
    {
        if (!pauseManager.isPaused)
        {
            Debug.Log("looking");
            Camera camera = Camera.main;
            float camOffset = -camera.transform.position.z;

            Vector3 mousePosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, camOffset);
            Vector3 worldPosition = camera.ScreenToWorldPoint(mousePosition);

            Vector2 direction = worldPosition - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0,0,angle - 90); // 90 is for up offset
        }
    }

    void ApplyWeaponData(PlayerData.Weapon weapon)
    {
        WeaponData data = weapon.data;
        bullet = data.bulletObj;
        bulletDamage = data.damage;
        bulletSpeed = data.speed;
        fireRate = data.fireRate;
        bulletSize = data.size;
        bulletRange = data.range;
        bulletCount = data.count;
        bulletAccuracy = data.accuracy;
        bulletVisualMesh = data.bulletVisualMesh;
    }

    void FireGuns()
    {
        for(int i = 0; i < playerData.equippedWeapons.Count; i++)
        {
            if (playerData.equippedWeapons[i].IncrimentTimer())
            {
                ApplyWeaponData(playerData.equippedWeapons[i]);
                Shoot();
            }
        }
    }

    void Shoot()
    {
        for(int j = 0; j < bulletCount; j++)
        {
            float randomOffsetFloat = Random.Range(-bulletAccuracy, bulletAccuracy);
            Quaternion rotationOffset = Quaternion.Euler(0, 0, randomOffsetFloat);
            SpawnBullet(transform.position, transform.rotation * rotationOffset, bulletVisualMesh);
            float defaultPitch = 1;
            soundManager.PlaySound(shootSound, defaultPitch);
        }
    }
        

    void SpawnBullet(Vector3 position, Quaternion rotation, GameObject visualMesh)
    {
        Bullet bulletPrefab = bullet.GetComponent<Bullet>();
        Bullet spawnedBullet = Instantiate(bulletPrefab, position, rotation);
        spawnedBullet.Init(rotation * Vector3.up);
        spawnedBullet.BulletVisualMesh = bulletVisualMesh;
        spawnedBullet.Damage = bulletDamage * PlayerStats.Mods[CrdMngr.Stats.Damage];
        spawnedBullet.MoveSpeed = bulletSpeed * PlayerStats.Mods[CrdMngr.Stats.BulletSpeed];
        spawnedBullet.BulletSize = bulletSize * PlayerStats.Mods[CrdMngr.Stats.BulletSize];
        spawnedBullet.BulletRange = bulletRange * PlayerStats.Mods[CrdMngr.Stats.BulletRange];
        spawnedBullet.isPlayerBullet = true;
    }

    bool ToggleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isShooting = !isShooting;
        }
        return isShooting;
    }

    

    GameObject DetectEnemy()
    {
        GameObject output = null;
        LayerMask enemyMask = LayerMask.GetMask("Enemy");

        Collider[] hits = Physics.OverlapSphere(
            transform.position, 
            enemyDetectionRadius, 
            enemyMask);
        if (hits.Length == 0)
        {
            return null;
        }

        for(int i = 0; i < hits.Length; i++)
        {
            
        }
        return output;
    }
    
}
