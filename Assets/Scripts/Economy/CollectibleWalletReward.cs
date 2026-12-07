// Connects collectible rewards to the player's wallet.

using UnityEngine;

public class CollectibleWalletReward : MonoBehaviour
{
    private Wallet wallet;

    private void Awake()
    {
        wallet = FindAnyObjectByType<Wallet>();
    }

    // Adds collected coins to the wallet.
    public void AwardCoins(int amount)
    {
        if (wallet == null)
        {
            Debug.LogWarning("CollectibleWalletReward: Wallet not found.");
            return;
        }

        // Ignore invalid coin rewards.
        if (amount <= 0)
            return;

        wallet.EarnFromGameplay(amount);

        // Play the coin pickup sound after awarding coins.
        AudioManager.Instance?.PlayCoinPickup();
    }
}