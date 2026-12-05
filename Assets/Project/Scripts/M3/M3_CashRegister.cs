// M3_CashRegister: keeps the scanned items, the chosen discount and the total, and shows them on the UI.
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class M3_CashRegister : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text itemText;
    public TMP_Text discountText;
    public TMP_Text totalText;

    [Header("Settings")]
    public string currencySymbol = "€";

    [Header("Random prices (for objects without M3_Product)")]
    public float minPrice = 0.5f;
    public float maxPrice = 15f;

    [Header("Events")]
    public UnityEvent onItemScanned;
    public UnityEvent onDiscountSelected;

    private readonly System.Collections.Generic.Dictionary<string, float> generatedPrices =
        new System.Collections.Generic.Dictionary<string, float>();

    private float total;
    private int itemCount;
    private float discountPercent;
    private bool checkedOut;

    public float Total => total;
    public float FinalTotal { get; private set; }
    public int ItemCount => itemCount;
    public bool CheckedOut => checkedOut;

    private void Start()
    {
        ClearTexts();
    }

    public void AddItem(GameObject item)
    {
        if (checkedOut) return;

        string itemName;
        float price;

        M3_Product product = item.GetComponent<M3_Product>();
        if (product != null)
        {
            itemName = product.productName;
            price = product.price;
        }
        else
        {
            if (!item.CompareTag("Untagged"))
                itemName = item.tag;
            else
                itemName = item.name.Replace("(Clone)", "").Trim();

            price = GetRandomPrice(itemName);
        }

        total += price;
        itemCount++;

        discountPercent = 0f;
        if (discountText != null) discountText.text = "";

        if (itemText != null)
            itemText.text = itemName + "  " + price.ToString("0.00") + " " + currencySymbol;

        onItemScanned.Invoke();
    }

    public bool SelectDiscount(float percent, string discountName)
    {
        if (checkedOut || itemCount == 0) return false;

        discountPercent = percent;

        if (discountText != null)
            discountText.text = discountName;

        if (itemText != null)
            itemText.text = "";

        onDiscountSelected.Invoke();
        return true;
    }

    public void Checkout()
    {
        if (checkedOut || itemCount == 0) return;

        FinalTotal = total * (1f - discountPercent / 100f);
        checkedOut = true;

        if (itemText != null) itemText.text = "";
        if (discountText != null) discountText.text = "";
        if (totalText != null)
            totalText.text = "Total: " + FinalTotal.ToString("0.00") + " " + currencySymbol;
    }

    public void ResetRegister()
    {
        total = 0f;
        itemCount = 0;
        discountPercent = 0f;
        FinalTotal = 0f;
        checkedOut = false;
        ClearTexts();
    }

    private void ClearTexts()
    {
        if (itemText != null) itemText.text = "";
        if (discountText != null) discountText.text = "";
        if (totalText != null) totalText.text = "";
    }

    private float GetRandomPrice(string key)
    {
        if (!generatedPrices.TryGetValue(key, out float price))
        {
            price = Mathf.Round(Random.Range(minPrice, maxPrice) * 2f) / 2f;
            price = Mathf.Max(price, 0.5f);
            generatedPrices[key] = price;
        }
        return price;
    }
}