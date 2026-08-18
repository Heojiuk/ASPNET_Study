using BusinessLayer.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HelloASP.Controllers
{
    /// <summary>
    /// Controller의 핵심요소는 ACTION을 정의하는 클래스입니다 .
    /// Aciond은 컨트롤러의 메서드다.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// 사용자 요청에 따른 Action 메서드
        /// </summary>
        /// <returns></returns>
        //public string Index()
        //{
        //    return "Hello, ASP.NET Core!";
        //}

        //해당 액션은 HTTP POST 방식으로만 호출됩니다.
        [HttpPost]
        public IActionResult Index(string userID, int pw)
        {
            //여기서 ID 검증, DB 조회 등을 수행할 수 있습니다.   
            //if, try atch 등을 사용하여 예외처리도 가능합니다.
            
            //
            return Redirect("/home/login");
        }

        public IActionResult Login()
        {
            //로그인 페이지를 보여줍니다.
            return View();
        }


        public IActionResult Index()
        {
            //Contoller 클래스에서 HTTP Request를 지원함.
            //string? userID = Request.Query["userID"];
            //string? age = Request.Query["age"];

            //return $"Hello, {userID}, {age}";

            return View();
        }





        /// <summary>
        /// return 타입에는 void나 string보다 IActionResult를 사용하는 것이 좋다.
        /// ACTION 함수에서의 결과를 MVC 패턴에 따라 처리할 수 있다.
        /// 따라서, 사용자에게 어떤 기술을 사용해서 화면을 보여줄 지 등의 복잡한 과정을 생략할 수 있다.
        /// </summary>
        /// <returns></returns>
        public IActionResult Test()
        {
            //로그인한 사용자 정보를 세션에서 가져옵니다.
            GetUserResponseDTO? loginUser = HttpContext.Session.Get<GetUserResponseDTO>("LoginUser");

            //ViewData는 MVC Controller 클래스에서 제공되는 딕셔너리! ViewData는 뷰에 데이터를 전달하는데 사용됩니다.
            ViewData["MyMsg"]= "hello, ASP.NET Core!";


            // ViewBag은 동적 속성을 사용하여 뷰에 데이터를 전달하는데 사용됩니다.
            //ViewBag.MyTest = "ViewBack!"; 
            //ViewBag.MyList = new List<string> { "apple", "banana", "cherry" };
            //ViewBag.MyNum = 5;

            var TestList = new List<string> { "tiger", "dog", "monkey"};

            string ? userID = loginUser?.UserID ?? "Unknown User";  

            TestList.Add(userID);
            return View(TestList); // View() 메서드는 뷰를 반환하는데 사용됩니다.

            // return View("~/Views/Index.cshtml"); // View() 메서드는 뷰를 반환하는데 사용됩니다.
            //return View(TestList); // View() 메서드는 뷰를 반환하는데 사용됩니다.
        }
    }
}
