using MMORPG_IFDS.Models.DTOs;
using MMORPG_IFDS.Models.Entities;
using MMORPG_IFDS.Repositories;
using MMORPG_IFDS.Services.Interfaces;

namespace MMORPG_IFDS.Services.Implements
{
    public class FraudService : IFraudService
    {
        private readonly AppDbContext _context; // DB 관리자

        // 생성자 주입: 사장님이 DB 관리자를 붙여줌
        public FraudService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> AnalyzeTradeAsync(FraudCheckRequest request)
        {
            // 1. 사기 여부 판별 로직 (임시: 100만 골드 초과면 사기)
            bool isFraud = request.TradePrice > 1000000;
            string resultMsg = isFraud ? "[경고] 시세 조작 의심" : "[정상] 거래 승인";

            // 2. 증거 기록 생성 (Entity 만들기)
            var log = new FraudJudgmentLog
            {
                BuyerId = request.BuyerId,
                SellerId = request.SellerId,
                TradePrice = request.TradePrice,
                IsFraud = isFraud,
                CreatedAt = DateTime.UtcNow
            };

            // 3. DB에 저장 (INSERT)
            _context.FraudLogs.Add(log);
            await _context.SaveChangesAsync(); // ★ 이 순간 진짜로 DB에 저장됨!

            // 4. 결과 반환 (Log ID를 포함해서 리턴하면 더 멋짐)
            return $"{resultMsg} (사건 번호: #{log.Id}번으로 기록됨)";
        }
    }
}