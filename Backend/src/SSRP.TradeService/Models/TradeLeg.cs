public sealed class TradeLeg
{
    public Guid Id {get;set;}
    public Guid TradeId{get;set;}
    public LegType LegType {get;set;} 
    public DateOnly SettlementDate{get;set;}
    public TradeDirection Direction{get;set;}
    public decimal Quantity{get;set;}
    public decimal CashAmount{get;set;}
    public LegStatus Status{get;set;} = LegStatus.Open;
}
