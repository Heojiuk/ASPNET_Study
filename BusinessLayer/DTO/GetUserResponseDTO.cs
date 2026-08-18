using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTO
{
    /// <summary>
    /// 비지니스 레이어에서 프레젠테이션 레이어(Controller)로 전달하기 위한 DTO
    /// </summary>
    public class GetUserResponseDTO
    {

        public int ID { get; set; }
        public string? UserID { get; set; }
        public string? UserName { get; set; }
        public int Point { get; set; }


    }
}
