using UnityEngine;

// Kasaya para girince parıltı saçar. Para azalınca (hırsız) bir şey yapmaz.
public class MoneySparkle : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private ParticleSystem sparkles;
    [SerializeField] private int count = 10;

    private int lastMoney;

    private void OnEnable()
    {
        lastMoney = wallet.Money;
        wallet.Changed += OnMoneyChanged;
    }

    private void OnDisable() { wallet.Changed -= OnMoneyChanged; }

    private void OnMoneyChanged(int money)
    {
        if (money > lastMoney) sparkles.Emit(count);
        lastMoney = money;
    }
}
