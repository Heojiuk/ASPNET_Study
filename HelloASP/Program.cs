using BusinessLayer.Services;
using DataAccessLayer.Mappers;

//빌더 객체를 얻어옴.
var builder = WebApplication.CreateBuilder(args);


//
string? connectionString = builder.Configuration.GetConnectionString("MSSQL")??"";

//builder.Services.AddControllers(); // 컨트롤러 서비스를 추가합니다.
builder.Services.AddControllersWithViews(); // 컨트롤러 서비스를 추가합니다.

// 빌더 객체에 서비스들을 등록합니다. 의존성 주입을 위한 설정입니다.
builder.Services.AddTransient<ILoginService,LoginService>();
builder.Services.AddTransient<ISQLHelper_LoginMapper, SQLHelper_LoginMapper>(provider=> new SQLHelper_LoginMapper(connectionString)); //람다 형식으로 파라미터를 적어준다.

builder.Services.AddSession(); // 세션 서비스를 추가합니다.

// 요청처리, 경로설정, 서비스 설정 등을 위한 빌더 객체를 사용합니다.
var app = builder.Build();

// 요청을 처리하는 핸들러를 등록합니다.
//app.MapGet("/", () => "Hello World!");

app.UseSession(); // 세션 미들웨어를 사용합니다.

//app.MapControllers(); // 컨트롤러를 매핑합니다.

//사용자의 요청을 받고 처리하도록 하는 함수. Route가 액션을 맵핑해준다. 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}" // 기본 경로 설정, Home 앞글자만 쓴다.
    );
app.Run();
