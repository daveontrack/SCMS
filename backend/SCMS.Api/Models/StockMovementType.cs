namespace SCMS.Api.Models;

public enum StockMovementType
{
    OpeningStock = 0,
    StockIncrease = 1,
    StockDecrease = 2,
    StockCorrection = 3,
    DamagedGoods = 4,
    ExpiredGoods = 5,
    StockReturn = 6,
    Reversal = 7
}
