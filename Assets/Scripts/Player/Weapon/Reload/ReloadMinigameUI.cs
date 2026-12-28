using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReloadMinigameUI : MonoBehaviour
{
    [Header("Основные ссылки")]
    [SerializeField] private GameObject minigamePanel;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Этап 1: Сброс старого магазина")]
    [SerializeField] private Button ejectButton;
    [SerializeField] private GameObject oldMagazineVisual;

    [Header("Этап 2: Вставка нового магазина")]
    [SerializeField] private DraggableReloadPart newMagPart;

    [Header("Этап 3: Передёргивание затвора")]
    [SerializeField] private DraggableReloadPart boltPart;

    private Weapon targetWeapon;
    private PlayerInputHandler playerInput;
    private InventoryGrid targetInventory;
    private InventoryItem pendingMagazineItem;
    private ItemData pendingMagazineData;

    private void Start()
    {
        minigamePanel.SetActive(false);

        ejectButton.onClick.AddListener(OnEjectClicked);
        newMagPart.OnSnappedToTarget += OnMagazineInserted;
        boltPart.OnSnappedToTarget += OnBoltPulled;
    }

    public void StartReload(Weapon weapon, PlayerInputHandler input, InventoryGrid inventory, InventoryItem newMagazineItem)
    {
        targetWeapon = weapon;
        playerInput = input;
        targetInventory = inventory;
        pendingMagazineItem = newMagazineItem;
        pendingMagazineData = newMagazineItem.data;

        playerInput.IsInMinigame = true;
        minigamePanel.SetActive(true);

        bool isEmptyReload = targetWeapon.CurrentMagazine == null || targetWeapon.CurrentMagazine.currentAmmo <= 0;

        oldMagazineVisual.SetActive(true);
        ejectButton.interactable = true;

        newMagPart.ResetPart(false);
        newMagPart.gameObject.SetActive(true);
        newMagPart.CanDrag = false;

        boltPart.ResetPart(isEmptyReload);
        boltPart.gameObject.SetActive(true);
        boltPart.CanDrag = false;

        if (statusText != null) statusText.text = "1. Нажми сброс магазина";
    }

    private void OnEjectClicked()
    {
        oldMagazineVisual.SetActive(false);
        ejectButton.interactable = false;

        newMagPart.CanDrag = true;
        if (statusText != null) statusText.text = "2. Вставь новый магазин";
    }

    private void OnMagazineInserted()
    {
        bool wasEmpty = targetWeapon.CurrentMagazine == null || targetWeapon.CurrentMagazine.currentAmmo <= 0;

        if (targetInventory != null)
            targetInventory.RemoveItem(pendingMagazineItem);

        Magazine newMag = new Magazine(
            pendingMagazineData.itemName,
            pendingMagazineData.caliber,
            pendingMagazineData.magazineCapacity,
            pendingMagazineItem.currentAmmo
        );
        Magazine oldMag = targetWeapon.SwapMagazine(newMag);

        if (targetInventory != null && oldMag != null)
        {
            InventoryItem returnedMagItem = new InventoryItem(pendingMagazineData, 1, oldMag.currentAmmo);
            targetInventory.TryAutoAddItem(returnedMagItem);
        }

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
