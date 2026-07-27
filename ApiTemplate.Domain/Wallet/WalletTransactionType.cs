namespace ApiTemplate.Domain.Wallet;

public enum WalletTransactionType
{
    MissionReward = 0,
    AdReward = 1,
    BetPlaced = 2,
    BetWin = 3,
    RaffleTicketPurchase = 4,
    RaffleWin = 5,
    PromoCode = 6,
    PayoutWithdrawal = 7,
    AdminAdjustment = 8
}
