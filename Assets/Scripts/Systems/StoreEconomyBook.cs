using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class StoreProduct
    {
        public string itemId;
        public string displayName;
        public int price;
    }

    [Serializable]
    public sealed class StoreInventoryEntry
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public sealed class StoreTransactionRecord
    {
        public string transactionId;
        public string storeId;
        public string storeName;
        public string itemId;
        public string itemName;
        public int quantity;
        public int unitPrice;
        public int totalPrice;
        public int balanceAfter;
        public string purchasedAt;
    }

    [Serializable]
    public sealed class StorePurchaseResult
    {
        public bool success;
        public string message;
        public int balanceAfter;
    }

    /// <summary>Local fictional currency, inventory, and convenience-store checkout. No real payments.</summary>
    public sealed class StoreEconomyBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public int nextSequence = 1;
            public int balance = 250;
            public int hydration = 75;
            public int satiety = 75;
            public long lastNeedsUpdateUtcTicks;
            public List<StoreInventoryEntry> inventory = new List<StoreInventoryEntry>();
            public List<StoreInventoryEntry> homeStorage = new List<StoreInventoryEntry>();
            public List<StoreTransactionRecord> transactions = new List<StoreTransactionRecord>();
        }

        private const int SaveVersion = 1;
        private const int StartingBalance = 250;
        private const int MaximumTransactions = 200;
        private const string SaveFileName = "store-economy.json";

        private static readonly StoreProduct[] Products =
        {
            new StoreProduct { itemId = "bottled_water", displayName = "Bottled Water", price = 2 },
            new StoreProduct { itemId = "snack_pack", displayName = "Snack Pack", price = 3 },
            new StoreProduct { itemId = "first_aid_kit", displayName = "Basic First Aid Kit", price = 25 },
            new StoreProduct { itemId = "flashlight_batteries", displayName = "Flashlight Batteries", price = 5 }
        };

        private int nextSequence = 1;
        private int balance = StartingBalance;
        private int hydration = 75;
        private int satiety = 75;
        private long lastNeedsUpdateUtcTicks;
        private float needsCheckTimer;
        private readonly List<StoreInventoryEntry> inventory = new List<StoreInventoryEntry>();
        private readonly List<StoreInventoryEntry> homeStorage = new List<StoreInventoryEntry>();
        private readonly List<StoreTransactionRecord> transactions = new List<StoreTransactionRecord>();

        public int Balance => balance;
        public int Hydration => hydration;
        public int Satiety => satiety;
        public string NeedsSummary => "HYDRATION " + hydration + "/100  |  SATIETY " + satiety + "/100";
        public IReadOnlyList<StoreProduct> Catalog => Products;
        public IReadOnlyList<StoreInventoryEntry> Inventory => inventory;
        public IReadOnlyList<StoreInventoryEntry> HomeStorage => homeStorage;
        public IReadOnlyList<StoreTransactionRecord> Transactions => transactions;
        public event Action EconomyChanged;

        private void Awake()
        {
            Load();
            if (lastNeedsUpdateUtcTicks <= 0)
            {
                lastNeedsUpdateUtcTicks = DateTime.UtcNow.Ticks;
                Save();
            }
            ApplyElapsedNeeds();
        }

        private void Update()
        {
            needsCheckTimer += Time.unscaledDeltaTime;
            if (needsCheckTimer < 60f) return;
            needsCheckTimer = 0f;
            ApplyElapsedNeeds();
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused) ApplyElapsedNeeds();
        }

        private void ApplyElapsedNeeds()
        {
            long now = DateTime.UtcNow.Ticks;
            if (lastNeedsUpdateUtcTicks <= 0)
            {
                lastNeedsUpdateUtcTicks = now;
                Save();
                return;
            }

            if (now < lastNeedsUpdateUtcTicks)
            {
                long previousTimestamp = lastNeedsUpdateUtcTicks;
                lastNeedsUpdateUtcTicks = now;
                if (!Save()) lastNeedsUpdateUtcTicks = previousTimestamp;
                return;
            }
            long elapsedTicks = now - lastNeedsUpdateUtcTicks;
            if (elapsedTicks <= 0L) return;
            long maximumElapsed = TimeSpan.FromHours(8).Ticks;
            long processedTicks = Math.Min(elapsedTicks, maximumElapsed);
            int decaySteps = (int)(processedTicks / TimeSpan.FromMinutes(30).Ticks);
            if (decaySteps <= 0) return;

            int oldHydration = hydration;
            int oldSatiety = satiety;
            long oldTimestamp = lastNeedsUpdateUtcTicks;
            hydration = Mathf.Max(0, hydration - decaySteps);
            satiety = Mathf.Max(0, satiety - decaySteps);
            long intervalTicks = TimeSpan.FromMinutes(30).Ticks;
            lastNeedsUpdateUtcTicks = elapsedTicks > maximumElapsed
                ? now
                : oldTimestamp + decaySteps * intervalTicks;
            if (!Save())
            {
                hydration = oldHydration;
                satiety = oldSatiety;
                lastNeedsUpdateUtcTicks = oldTimestamp;
                return;
            }
            EconomyChanged?.Invoke();
        }

        public StoreProduct FindProduct(string itemId)
        {
            foreach (StoreProduct product in Products)
                if (product != null && product.itemId == itemId) return product;
            return null;
        }

        public int GetInventoryQuantity(string itemId)
        {
            StoreInventoryEntry entry = inventory.Find(item => item != null && item.itemId == itemId);
            return entry != null ? entry.quantity : 0;
        }

        public int GetHomeStorageQuantity(string itemId)
        {
            StoreInventoryEntry entry = homeStorage.Find(item => item != null && item.itemId == itemId);
            return entry != null ? entry.quantity : 0;
        }

        public string GetHomeStorageSummary()
        {
            var summary = new StringBuilder();
            foreach (StoreInventoryEntry item in homeStorage)
            {
                StoreProduct product = FindProduct(item.itemId);
                if (item.quantity <= 0 || product == null) continue;
                if (summary.Length > 0) summary.Append("  |  ");
                summary.Append(product.displayName).Append(" x").Append(item.quantity);
            }
            return summary.Length > 0 ? summary.ToString() : "Home storage empty";
        }

        public bool UseConsumable(string itemId)
        {
            bool isWater = itemId == "bottled_water";
            bool isSnack = itemId == "snack_pack";
            if (!isWater && !isSnack) return false;

            StoreInventoryEntry entry = inventory.Find(item => item != null && item.itemId == itemId);
            if (entry == null || entry.quantity <= 0) return false;
            if ((isWater && hydration >= 100) || (isSnack && satiety >= 100)) return false;

            int oldQuantity = entry.quantity;
            int oldHydration = hydration;
            int oldSatiety = satiety;
            SetQuantity(inventory, itemId, oldQuantity - 1);
            if (isWater) hydration = Mathf.Min(100, hydration + 25);
            if (isSnack) satiety = Mathf.Min(100, satiety + 20);
            if (!Save())
            {
                SetQuantity(inventory, itemId, oldQuantity);
                hydration = oldHydration;
                satiety = oldSatiety;
                return false;
            }
            EconomyChanged?.Invoke();
            return true;
        }

        public bool DepositToHomeStorage(string itemId, int quantity)
        {
            return TransferItem(itemId, quantity, inventory, homeStorage);
        }

        public bool WithdrawFromHomeStorage(string itemId, int quantity)
        {
            return TransferItem(itemId, quantity, homeStorage, inventory);
        }

        private bool TransferItem(string itemId, int quantity,
            List<StoreInventoryEntry> source, List<StoreInventoryEntry> destination)
        {
            if (FindProduct(itemId) == null || quantity < 1 || quantity > 10) return false;
            int sourceBefore = GetQuantity(source, itemId);
            int destinationBefore = GetQuantity(destination, itemId);
            if (sourceBefore < quantity || destinationBefore + quantity > 999) return false;

            SetQuantity(source, itemId, sourceBefore - quantity);
            SetQuantity(destination, itemId, destinationBefore + quantity);
            if (!Save())
            {
                SetQuantity(source, itemId, sourceBefore);
                SetQuantity(destination, itemId, destinationBefore);
                return false;
            }
            EconomyChanged?.Invoke();
            return true;
        }

        private static int GetQuantity(List<StoreInventoryEntry> list, string itemId)
        {
            StoreInventoryEntry entry = list.Find(item => item != null && item.itemId == itemId);
            return entry != null ? entry.quantity : 0;
        }

        private static void SetQuantity(List<StoreInventoryEntry> list, string itemId, int quantity)
        {
            StoreInventoryEntry entry = list.Find(item => item != null && item.itemId == itemId);
            if (quantity <= 0)
            {
                if (entry != null) list.Remove(entry);
                return;
            }
            if (entry == null)
            {
                entry = new StoreInventoryEntry { itemId = itemId };
                list.Add(entry);
            }
            entry.quantity = quantity;
        }

        public string GetInventorySummary()
        {
            var summary = new StringBuilder();
            foreach (StoreInventoryEntry item in inventory)
            {
                StoreProduct product = FindProduct(item.itemId);
                if (item.quantity <= 0 || product == null) continue;
                if (summary.Length > 0) summary.Append("  |  ");
                summary.Append(product.displayName).Append(" x").Append(item.quantity);
            }
            return summary.Length > 0 ? summary.ToString() : "Inventory empty";
        }

        public bool TrySpendCredits(int amount)
        {
            if (amount < 1 || amount > 1000 || balance < amount) return false;
            int previousBalance = balance;
            balance -= amount;
            if (!Save())
            {
                balance = previousBalance;
                return false;
            }
            EconomyChanged?.Invoke();
            return true;
        }

        public bool RefundCredits(int amount)
        {
            if (amount < 1 || amount > 1000 || balance > int.MaxValue - amount) return false;
            int previousBalance = balance;
            balance += amount;
            if (!Save())
            {
                balance = previousBalance;
                return false;
            }
            EconomyChanged?.Invoke();
            return true;
        }

        public StorePurchaseResult Purchase(ConvenienceStoreInteraction store,
            Vector3 playerPosition, string itemId, int quantity)
        {
            if (store == null || !store.IsOpen || !store.IsInRange(playerPosition))
                return Result(false, "Stand near the open store to purchase.");
            if (quantity < 1 || quantity > 10)
                return Result(false, "Quantity must be between 1 and 10.");

            StoreProduct product = FindProduct(itemId);
            if (product == null) return Result(false, "Product is unavailable.");
            int total = product.price * quantity;
            if (total > balance) return Result(false, "Not enough County Credits.");

            int oldBalance = balance;
            int oldQuantity = GetInventoryQuantity(itemId);
            if (oldQuantity + quantity > 999)
                return Result(false, "Inventory stack limit reached.");
            int oldSequence = nextSequence;
            StoreInventoryEntry entry = inventory.Find(item => item != null && item.itemId == itemId);
            bool createdInventoryEntry = entry == null;
            if (createdInventoryEntry)
            {
                entry = new StoreInventoryEntry { itemId = itemId, quantity = 0 };
                inventory.Add(entry);
            }

            balance -= total;
            entry.quantity += quantity;
            var transaction = new StoreTransactionRecord
            {
                transactionId = "STORE-" + nextSequence.ToString("000000"),
                storeId = store.StoreId,
                storeName = store.DisplayName,
                itemId = product.itemId,
                itemName = product.displayName,
                quantity = quantity,
                unitPrice = product.price,
                totalPrice = total,
                balanceAfter = balance,
                purchasedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            nextSequence++;
            transactions.Add(transaction);
            StoreTransactionRecord trimmedTransaction = null;
            if (transactions.Count > MaximumTransactions)
            {
                trimmedTransaction = transactions[0];
                transactions.RemoveAt(0);
            }

            if (!Save())
            {
                balance = oldBalance;
                nextSequence = oldSequence;
                entry.quantity = oldQuantity;
                if (createdInventoryEntry) inventory.Remove(entry);
                transactions.Remove(transaction);
                if (trimmedTransaction != null) transactions.Insert(0, trimmedTransaction);
                return Result(false, "Purchase could not be saved. No charge was kept.");
            }

            EconomyChanged?.Invoke();
            return Result(true, "Purchased " + quantity + " x " + product.displayName +
                " for " + total + " County Credits.", balance);
        }

        private StorePurchaseResult Result(bool success, string message, int? currentBalance = null)
        {
            return new StorePurchaseResult
            {
                success = success,
                message = message,
                balanceAfter = currentBalance ?? balance
            };
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data))
            {
                balance = StartingBalance;
                Save();
                return;
            }
            if (data.version != SaveVersion || data.inventory == null || data.transactions == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Store economy save has an unsupported format; creating a fresh local wallet.");
                balance = StartingBalance;
                inventory.Clear();
                transactions.Clear();
                nextSequence = 1;
                Save();
                return;
            }

            balance = Mathf.Max(0, data.balance);
            hydration = Mathf.Clamp(data.hydration, 0, 100);
            satiety = Mathf.Clamp(data.satiety, 0, 100);
            lastNeedsUpdateUtcTicks = data.lastNeedsUpdateUtcTicks;
            nextSequence = Mathf.Max(1, data.nextSequence);
            inventory.Clear();
            foreach (StoreInventoryEntry item in data.inventory)
            {
                if (item == null || FindProduct(item.itemId) == null || item.quantity <= 0) continue;
                StoreInventoryEntry existing = inventory.Find(value => value.itemId == item.itemId);
                if (existing == null) inventory.Add(item);
                else existing.quantity = Mathf.Min(999, existing.quantity + Mathf.Clamp(item.quantity, 1, 999));
            }
            homeStorage.Clear();
            if (data.homeStorage != null)
            {
                foreach (StoreInventoryEntry item in data.homeStorage)
                {
                    if (item == null || FindProduct(item.itemId) == null || item.quantity <= 0) continue;
                    StoreInventoryEntry existing = homeStorage.Find(value => value.itemId == item.itemId);
                    if (existing == null) homeStorage.Add(item);
                    else existing.quantity = Mathf.Min(999, existing.quantity + Mathf.Clamp(item.quantity, 1, 999));
                }
            }
            transactions.Clear();
            transactions.AddRange(data.transactions.FindAll(item => item != null &&
                !string.IsNullOrEmpty(item.transactionId)));
            if (transactions.Count > MaximumTransactions)
                transactions.RemoveRange(0, transactions.Count - MaximumTransactions);
            foreach (StoreTransactionRecord item in transactions)
                if (item.transactionId.StartsWith("STORE-", StringComparison.Ordinal) &&
                    int.TryParse(item.transactionId.Substring(6), out int number))
                    nextSequence = Mathf.Max(nextSequence, number + 1);
        }

        private bool Save()
        {
            return LocalJsonSave.TrySave(SaveFileName, new SaveData
            {
                nextSequence = nextSequence,
                balance = balance,
                hydration = hydration,
                satiety = satiety,
                lastNeedsUpdateUtcTicks = lastNeedsUpdateUtcTicks,
                inventory = inventory,
                homeStorage = homeStorage,
                transactions = transactions
            });
        }
    }
}