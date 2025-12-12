using Microsoft.EntityFrameworkCore;
using MMORPG_IFDS.Repositories;
using MMORPG_IFDS.Services.Implements; // 나중에 서비스 만들면 필요
using MMORPG_IFDS.Services.Interfaces; // 나중에 필요

var builder = WebApplication.CreateBuilder(args);

// [DB 연결 설정]
// 1. appsettings.json에서 "DefaultConnection"이라고 적힌 주소를 가져옴
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. MySQL 서버에 연결하고, 관리자(AppDbContext)를 등록함
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ★ 전문가 등록: "IFraudService를 찾으면 FraudService를 갖다 써라"
builder.Services.AddScoped<IFraudService, FraudService>();
builder.Services.AddControllers();

// [1] 서비스(컨테이너) 등록
builder.Services.AddControllers(); // 컨트롤러 기능 켜기
builder.Services.AddEndpointsApiExplorer(); // API 탐색 기능 켜기
builder.Services.AddSwaggerGen(); // ★ 스웨거 생성기 등록

var app = builder.Build();

// [2] 파이프라인(미들웨어) 설정
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // ★ 스웨거 JSON 문서 생성 허용
    app.UseSwaggerUI(); // ★ 스웨거 UI 웹페이지 허용
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // 컨트롤러와 URL 연결

app.Run();