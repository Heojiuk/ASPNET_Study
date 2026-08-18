using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTO
{
    public class GetUserDTO
    {

        /// <summary>
        ///  [Requered]를 추가해 유효성 검사를 수행합니다.    
        ///  값을 반드시 입력해야지만 유효한 DTO로 간주합니다.
        ////// </summary>

        [Required(ErrorMessage = "필수로 입력하세요.")]
        [StringLength(50,MinimumLength =5)]
        public string? UserID { get; set; }


        //DataType.Password는 비밀번호 입력을 하면 특수문자로 보이게 된다.
        [DataType(DataType.Password)]
        [Required]
        public string? Password { get; set; }

        [Compare("Password")]
        public string? PasswordComfoirm { get; set; }
    }
}
