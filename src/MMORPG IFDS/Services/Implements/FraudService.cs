using MMORPG_IFDS.Services.Interfaces;
using MMORPG_IFDS.Models.DTOs;

namespace MMORPG_IFDS.Services.Implements
{
    // 실제 사기 탐지 전문가 (인터페이스 상속)
    public class FraudService : IFraudService
    {
        public async Task<string> AnalyzeTradeAsync(FraudCheckRequest request)
        {
            // 나중에 여기에 [가격 검증] -> [정보 비대칭] -> [NLP 분석] 로직이 들어갑니다.
            // 지금은 임시로 가격이 100만 골드 넘으면 "사기 의심"이라고 판단해봅시다.

            await Task.Delay(100); // 분석하는 척 (0.1초 대기)

            if (request.TradePrice > 1000000)
            {
                return "[경고] 시세 조작이 의심됩니다. (가격 과도)";
            }

            return "[정상] 문제 없는 거래입니다.";
        }
    }
}