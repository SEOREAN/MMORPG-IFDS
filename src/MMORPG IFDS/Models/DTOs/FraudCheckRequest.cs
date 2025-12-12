namespace MMORPG_IFDS.Models.DTOs
{
    // API로 들어오는 "사기 탐지 요청" 데이터 가방
    public class FraudCheckRequest
    {
        public string BuyerId { get; set; } = string.Empty; // 구매자
        public string SellerId { get; set; } = string.Empty; // 판매자
        public string ItemId { get; set; } = string.Empty;   // 아이템 ID
        public decimal TradePrice { get; set; }             // 거래 가격
        public DateTime TradeTime { get; set; }             // 거래 시간
    }
}