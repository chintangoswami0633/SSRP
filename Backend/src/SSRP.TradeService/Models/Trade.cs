

public abstract class Trade
{
    public Guid Id{get;set;}
    public string TradeReference{get;set;} = string.Empty;
    public string Counterparty { get; set; } = string.Empty;
    public string SecurityId { get; set; } = string.Empty;
    public string SettlementVenue { get; set; } = string.Empty;
    public string SettlementAccount { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
}