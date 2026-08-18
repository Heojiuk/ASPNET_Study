
using BusinessLayer.DTO;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelloASP.Controllers
{
    public class LoginController : Controller
    {
        private ILoginService loginService;
        public LoginController(ILoginService service)
        {
            loginService = service;
        }

        public IActionResult NewUser()
        {
            return View();
        }

        /// <summary>
        /// Post 방식으로 사용자 정보를 입력받아 새로운 사용자를 생성하는 액션 메서드입니다.
        /// </summary>
        /// <returns></returns>
        //[HttpPost]
        //public IActionResult CreateUser(string userid, string username, int point)
        //{
        //    USER user = new USER
        //    {
        //        UserID = userid,
        //        UserName = username,
        //        Point = point
        //    };

        //    return View();
        //}

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDTO createUserDTO)
        {

            await loginService.CreateUser(createUserDTO);

            return Redirect("/home/index");
        }

        public async Task<IActionResult> GetUser(GetUserDTO getuserDTO)
        {
            //ModelState.IsValid는 모든 유효성 검사 결과를 확인하는 속성입니다.
            //서버측에서 사용자가 올바르게 입력했는지 체크
            //Requrid 속성을 썼기에 값이 없다면 false가 나옴
            if (ModelState.IsValid)
            {
                GetUserResponseDTO? responseDTO = await loginService.GetUser(getuserDTO);

                //form에 접근하여 Session에 저장된 사용자 정보를 가지고
                //다시 로그인을 하지 않고 로그인된 정보를 가지고 알 수 있음.
                HttpContext.Session.Set("LoginUser", responseDTO);

                return Redirect("/home/index");
            }
            else
            {
                return Redirect("/login/SearchUserID");
            }
        }

        public IActionResult SearchUserID()
        {
            return View();
        }
    }
}
