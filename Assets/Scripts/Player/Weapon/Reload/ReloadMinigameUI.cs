using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReloadMinigameUI : MonoBehaviour
{
    [Header("Основные ссылки")]
    [SerializeField] private GameObject minigamePanel;       // Корневая панель UI мини-игры
    [SerializeField] private TextMeshProUGUI statusText;     // Подсказка игроку (что делать сейчас)

    [Header("Этап 1: Сброс старого магазина")]
    [SerializeField] private Button ejectButton;             // Кнопка защёлки сброса
    [SerializeField] private GameObject oldMagazineVisual;   // Картинка старого магазина в оружии

    [Header("Этап 2: Вставка нового магазина")]
    [SerializeField] private DraggableReloadPart newMagPart; // Перетаскиваемый новый магазин

    [Header("Этап 3: Передёргивание затвора")]
    [SerializeField] private DraggableReloadPart boltPart;   // Перетаскиваемая ручка затвора

    private Weapon targetWeapon;
    private PlayerInputHandler playerInput;
    private PlayerInventory targetInventory;
    private Magazine pendingMagazine; // Новый магазин, который будет вставлен

    private void Start()
    {
        minigamePanel.SetActive(false);

        // Подписываемся на действия игрока в UI
        ejectButton.onClick.AddListener(OnEjectClicked);
        newMagPart.OnSnappedToTarget += OnMagazineInserted;
        boltPart.OnSnappedToTarget += OnBoltPulled;
    }

    // Запуск мини-игры из скрипта Weapon
    public void StartReload(Weapon weapon, PlayerInputHandler input, PlayerInventory inventory, Magazine newMagazine)
    {
        targetWeapon = weapon;
        playerInput = input;
        targetInventory = inventory;
        pendingMagazine = newMagazine;

        playerInput.IsInMinigame = true;
        minigamePanel.SetActive(true);

        // Проверяем, пуст ли магазин (встал ли пистолет на затворную задержку)
        bool isEmptyReload = targetWeapon.CurrentMagazine == null || targetWeapon.CurrentMagazine.currentAmmo <= 0;

        // Этап 1: Старый магазин на месте, кнопка сброса активна
        oldMagazineVisual.SetActive(true);
        ejectButton.interactable = true;

        // Этап 2: Новый магазин виден, но пока заблокирован
        newMagPart.ResetPart(false);
        newMagPart.gameObject.SetActive(true);
        newMagPart.CanDrag = false;

        // Этап 3: Затвор на месте; если магазин пуст — стоит сзади на задержке!
        boltPart.ResetPart(isEmptyReload);
        boltPart.gameObject.SetActive(true);
        boltPart.CanDrag = false;

        if (statusText != null) statusText.text = "1. Нажми сброс магазина";
    }

    private void OnEjectClicked()
    {
        oldMagazineVisual.SetActive(false);
        ejectButton.interactable = false;

        // Разрешаем тащить новый магазин
        newMagPart.CanDrag = true;
        if (statusText != null) statusText.text = "2. Вставь новый магазин";
    }

    private void OnMagazineInserted()
    {
        bool wasEmpty = targetWeapon.CurrentMagazine == null || targetWeapon.CurrentMagazine.currentAmmo <= 0;

        // 1. Забираем новый магазин из рюкзака
        if (targetInventory != null)
            targetInventory.RemoveMagazine(pendingMagazine);

        // 2. Меняем магазин в оружии и получаем старый
        Magazine oldMag = targetWeapon.SwapMagazine(pendingMagazine);

        // 3. Возвращаем старый магазин обратно в рюкзак (с его остатком патронов!)
        if (targetInventory != null && oldMag != null)
            targetInventory.AddMagazine(oldMag);

        if (wasEmpty)
        {
            boltPart.CanDrag = true;
            if (statusText != null) statusText.text = "3. Передёрни затвор";
        }
        else
        {
            CloseMinigame();
            Debug.Log("Тактическая перезарядка завершена!");
        }
    }


    // Этап 3 пройден — перезарядка завершена!
    private void OnBoltPulled()
    {
        CloseMinigame();
        Debug.Log("Перезарядка завершена!");
    }

    public void CancelReload()
    {
        CloseMinigame();
        Debug.Log("Перезарядка отменена!");
    }

    private void CloseMinigame()
    {
        if (playerInput != null)
            playerInput.IsInMinigame = false;

        minigamePanel.SetActive(false);
    }
}
