using MMORPG_IFDS.Models.DTOs;

namespace MMORPG_IFDS.Services.Interfaces
{
    // 사기 탐지 전문가가 갖춰야 할 능력(Method) 정의
    public interface IFraudService
    {
        // 요청을 받아서 "사기 여부 결과"를 반환하는 능력
        Task<string> AnalyzeTradeAsync(FraudCheckRequest request);
    }
}