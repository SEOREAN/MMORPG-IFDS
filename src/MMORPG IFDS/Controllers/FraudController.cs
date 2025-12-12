using Microsoft.AspNetCore.Mvc;
using MMORPG_IFDS.Models.DTOs;
using MMORPG_IFDS.Services.Interfaces; // ★ 전문가 연락처(인터페이스) 참조

namespace MMORPG_IFDS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraudController : ControllerBase
    {
        // 전문가를 모셔올 빈 자리 (읽기 전용)
        private readonly IFraudService _fraudService;

        // ★ 생성자 주입 (DI): 사장님이 전문가를 여기에 넣어줍니다.
        public FraudController(IFraudService fraudService)
        {
            _fraudService = fraudService;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("Pong! AXIOM Server is running.");
        }

        [HttpPost("check")]
        // ★ 비동기(Async)로 변경: 전문가가 일하는 동안 다른 손님도 받기 위해
        public async Task<IActionResult> CheckFraud([FromBody] FraudCheckRequest request)
        {
            // 1. 전문가에게 분석 요청 (일 시키기)
            var resultMessage = await _fraudService.AnalyzeTradeAsync(request);

            // 2. 전문가의 의견을 그대로 손님에게 전달
            return Ok(new
            {
                Message = "분석 완료",
                RequestItem = request.ItemId,
                RequestPrice = request.TradePrice,
                // ★ 전문가의 소견서 첨부
                AnalysisResult = resultMessage
            });
        }
    }
}