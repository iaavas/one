using UnityEngine;

namespace OneLineDraw.Economy
{
    public class CurrencyService : MonoBehaviour
    {
        private const string CoinKey = "one_line_draw_coins";

        public int Coins => PlayerPrefs.GetInt(CoinKey, 0);

        public void AwardCoins(int amount)
        {
            int newVal = Coins + Mathf.Max(0, amount);
            PlayerPrefs.SetInt(CoinKey, newVal);
        }

        public bool SpendCoins(int amount)
        {
            if (Coins < amount) return false;
            PlayerPrefs.SetInt(CoinKey, Coins - amount);
            return true;
        }
    }
}
