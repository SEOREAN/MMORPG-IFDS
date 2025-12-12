using Microsoft.EntityFrameworkCore;
using MMORPG_IFDS.Models.Entities;

namespace MMORPG_IFDS.Repositories
{
    // 우리 서버의 전담 DB 관리자
    public class AppDbContext : DbContext
    {
        // 생성자: 설정값(접속 주소 등)을 받아서 부모(DbContext)에게 전달
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // 관리할 테이블 목록 등록
        public DbSet<FraudJudgmentLog> FraudLogs { get; set; }
    }
}