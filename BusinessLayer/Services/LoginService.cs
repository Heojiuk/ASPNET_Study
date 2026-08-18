using AutoMapper;
using BusinessLayer.DTO;
using DataAccessLayer.Mappers;
using DataAccessLayer.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class LoginService : ILoginService, ILoggerFactory
    {
        ISQLHelper_LoginMapper loginMapper;

        private readonly ILoggerFactory loggerFactory = new LoggerFactory();
        public LoginService(ISQLHelper_LoginMapper loginMapper)
        {
            this.loginMapper = loginMapper;
        }

        public void AddProvider(ILoggerProvider provider)
        {
            throw new NotImplementedException();
        }

        public ILogger CreateLogger(string categoryName)
        {
            throw new NotImplementedException();
        }

        public async Task CreateUser(CreateUserDTO cuDTO)
        {

            try
            {
                //유효성 검사 (예: null 체크, 길이 체크 등)을 수행합니다.

                //엔터프라이즈 아키텍쳐 변경 시 비지니스 룰을 적어준다.
                //예를들어 합계 금액이 0원 이상이어야 한다 이런 룰
                //DTO <-> Entity 변환 과정수행
                //간단 처리해주는 라이브러리 존재함.

                // Configure AutoMapper
                var configuration = new MapperConfiguration(cfg => cfg.CreateMap<CreateUserDTO, USER>(), loggerFactory);

                // Perform mapping
                Mapper mapper = new Mapper(configuration);

                //MAP 함수를 통해 DTO를 Entity로 변환 CreateUserDTO -> USER
                USER user = mapper.Map<CreateUserDTO, USER>(cuDTO);

                await loginMapper.Create(user);
            }
            catch (Exception)
            {

                throw;
            }
        }



        public async Task<GetUserResponseDTO?> GetUser(GetUserDTO getuserDTO)
        {
            var configuration = new MapperConfiguration(cfg => { }, loggerFactory);

            // Perform mapping
            Mapper mapper = new Mapper(configuration);
            Dictionary<string, object> dc = mapper.Map<GetUserDTO, Dictionary<string, object>>(getuserDTO);
            dc.Remove("Password");//DB에 Password가 없어서 데이터 제거 후 컬럼 맞춤
           
            ProcedureCaller pc = new ProcedureCaller();
            // SMSS의 프로시저를 호출, 

            //많은 대기업들이 sp_usertest에 해당하는 MSSQL 프로시저를 작성해놓고 사용 및 교체
            //DTO만 교체해서 이 함수를 사용함.
            DataTable dt = await pc.RequestProcedure("sp_usertest", dc);

            GetUserResponseDTO responseDTO = new GetUserResponseDTO();
            
            foreach(DataRow row in dt.Rows)
            {
                responseDTO.ID = Convert.ToInt32(row["ID"]);
                responseDTO.UserID = row["UserID"].ToString();
                responseDTO.UserName = row["UserName"].ToString();
                responseDTO.Point = Convert.ToInt32(row["Point"]);
            }
            return responseDTO;
        }


        public void Dispose()
        {

        }

        public Task<List<GetAlluserResponseDTO>> GetAllUser()
        {
            throw new NotImplementedException();
        }
    }
}
