using TMPro;
using UnityEngine;

public class M3_CashRegister : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text itemText;      // last scanned item + price
    public TMP_Text discountText;  // chosen discount
    public TMP_Text totalText;     // final total (after the lever)

    [Header("Settings")]
    public string currencySymbol = "€";

    [Header("Random prices (for objects without M3_Product)")]
    public float minPrice = 0.5f;
    public float maxPrice = 15f;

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

    // Called by the scanner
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

        // A new scan clears the chosen discount, so the UI never overlaps
        discountPercent = 0f;
        if (discountText != null) discountText.text = "";

        // Only the last scanned item is shown
        if (itemText != null)
            itemText.text = itemName + "  " + price.ToString("0.00") + " " + currencySymbol;
    }

    // Called by the discount buttons. Returns false if it was not accepted.
    public bool SelectDiscount(float percent, string discountName)
    {
        if (checkedOut || itemCount == 0) return false;

        discountPercent = percent;

        if (discountText != null)
            discountText.text = discountName;

        // The item price disappears
        if (itemText != null)
            itemText.text = "";

        return true;
    }

    // Called when the lever is pulled down
    public void Checkout()
    {
        if (checkedOut || itemCount == 0) return;

        FinalTotal = total * (1f - discountPercent / 100f);
        checkedOut = true;

        // Item and discount UI disappear, only the total stays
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

    // Test it without the lever: right-click the script title in Play mode
    [ContextMenu("Test Checkout")]
    private void TestCheckout() => Checkout();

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