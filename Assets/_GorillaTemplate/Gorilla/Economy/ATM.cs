using System;
using System.Threading.Tasks;
using Normal.GorillaTemplate.Keyboard;
using TMPro;
using UnityEngine;

namespace Normal.GorillaTemplate
{
    public class ATM : Keyboard.Keyboard
    {
        [SerializeField]
        private string _metaSKU;

        [SerializeField]
        private string _virtualCurrencyCode = "BN";

        [SerializeField]
        private int _virtualCurrencyAmount = 1000;

        [Header("UI")]
        [SerializeField]
        private TMP_Text _balanceText;

        [SerializeField]
        private TMP_Text _nameText;

        [SerializeField]
        private TMP_Text _priceText;

        [SerializeField]
        private AudioSource _purchaseSFX;

        private bool _ready;

        private async void Start()
        {
            //
            // WAIT UNTIL META PLATFORM IS INITIALIZED
            //
            while (!MetaPlatformManager.isInitialized)
            {
                await Task.Delay(100);
            }

            //
            // WAIT UNTIL PLAYFAB IS INITIALIZED
            //
            while (!PlayFabManager.isLoggedIn)
            {
                await Task.Delay(100);
            }

            _ready = true;

            //
            // Balance UI
            //
            PlayFabManager.onCurrencyBalanceChanged += OnBalanceChanged;

            OnBalanceChanged(
                _virtualCurrencyCode,
                PlayFabManager.GetCurrencyBalance(_virtualCurrencyCode)
            );

            //
            // Clear labels
            //
            if (_nameText != null)
                _nameText.text = "";

            if (_priceText != null)
                _priceText.text = "";

            //
            // Load product info
            //
            try
            {
                var product =
                    await MetaHorizonStoreManager.GetProductDetailsAsync(_metaSKU);

                if (product != null)
                {
                    if (_nameText != null)
                        _nameText.text = product.Name;

                    if (_priceText != null)
                        _priceText.text = product.FormattedPrice;

                    Debug.Log($"Loaded product: {product.Name}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load product details: {ex}");
            }
        }

        private void OnDestroy()
        {
            PlayFabManager.onCurrencyBalanceChanged -= OnBalanceChanged;
        }

        private void OnBalanceChanged(string currencyCode, int newBalance)
        {
            if (_balanceText != null &&
                currencyCode == _virtualCurrencyCode)
            {
                _balanceText.text =
                    $"Account balance:\n{newBalance} Bananas";
            }
        }

        public override void NotifyButtonPressed(KeyboardButtonData data)
        {
            base.NotifyButtonPressed(data);

            if (!_ready)
                return;

            if (data.Type == KeyboardButtonType.Enter)
            {
                _ = PurchaseAsync();
            }
        }

        private async Task PurchaseAsync()
        {
            try
            {
                var success = await MetaHorizonStoreManager.PurchaseAsync(
                    _metaSKU,
                    async purchase =>
                    {
                        return await PlayFabManager.AddCurrencyAsync(
                            _virtualCurrencyCode,
                            _virtualCurrencyAmount
                        );
                    });

                if (success)
                {
                    Debug.Log("Purchase successful.");

                    if (_purchaseSFX != null)
                    {
                        _purchaseSFX.Play();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Purchase failed: {ex}");
            }
        }
    }
}