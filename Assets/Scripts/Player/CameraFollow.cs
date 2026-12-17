using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Цель слежения")]
    [SerializeField] private Transform target; // Сюда перетащи своего игрока

    [Header("Настройки")]
    [SerializeField] private float smoothSpeed = 10f; // Плавность (чем больше, тем жёстче привязка)
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f); // Обязательно Z = -10 для 2D!

    // LateUpdate срабатывает ПОСЛЕ того, как игрок подвинулся в Update/FixedUpdate (убирает дёрганье)
    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.fixedDeltaTime);
    }

    // Пригодится в мультиплеере (Пункт 10), чтобы камера привязалась к локальному игроку при спавне
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
