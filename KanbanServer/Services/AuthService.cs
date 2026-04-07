using KanbanServer.Models;
using KanbanServer.Repositories;
using KanbanShared.DTOs;

namespace KanbanServer.Services
{
    public class AuthService
    {
        private readonly UserRepository userRepository;

        public AuthService()
        {
            userRepository = new UserRepository();
        }

        public string Register(RegisterRequestDto requestDto)
        {
            if (requestDto == null)
                return "회원가입 요청 데이터가 없습니다.";

            if (string.IsNullOrWhiteSpace(requestDto.Id))
                return "아이디를 입력해주세요.";

            if (string.IsNullOrWhiteSpace(requestDto.Password))
                return "비밀번호를 입력해주세요.";

            if (string.IsNullOrWhiteSpace(requestDto.Name))
                return "이름을 입력해주세요.";

            if (userRepository.ExistsByUserId(requestDto.Id))
                return "이미 사용 중인 아이디입니다.";

            UserModel user = new UserModel();
            user.UserId = requestDto.Id;
            user.Password = requestDto.Password;
            user.Name = requestDto.Name;
            user.Rank = requestDto.Rank;
            user.IsApproved = false;
            user.IsAdmin = false;

            userRepository.Insert(user);

            return "회원가입 요청이 정상적으로 접수되었습니다.";
        }

        public LoginResponseDto Login(LoginRequestDto requestDto)
        {
            LoginResponseDto responseDto = new LoginResponseDto();

            if (requestDto == null)
            {
                responseDto.Success = false;
                responseDto.Message = "로그인 요청 데이터가 없습니다.";
                return responseDto;
            }

            if (string.IsNullOrWhiteSpace(requestDto.Id))
            {
                responseDto.Success = false;
                responseDto.Message = "아이디를 입력해주세요.";
                return responseDto;
            }

            if (string.IsNullOrWhiteSpace(requestDto.Password))
            {
                responseDto.Success = false;
                responseDto.Message = "비밀번호를 입력해주세요.";
                return responseDto;
            }

            UserModel user = userRepository.GetByUserId(requestDto.Id);

            if (user == null)
            {
                responseDto.Success = false;
                responseDto.Message = "존재하지 않는 아이디 입니다.";
                return responseDto;
            }

            if (user.Password != requestDto.Password)
            {
                responseDto.Success = false;
                responseDto.Message = "비밀번호가 일치하지 않습니다.";
                return responseDto;
            }

            if (user.IsApproved == false)
            {
                responseDto.Success = false;
                responseDto.Message = "관리자 승인 대기중 입니다.";
                return responseDto;
            }

            responseDto.Success = true;
            responseDto.Message = "로그인 성공";
            responseDto.UserId = user.UserId;
            responseDto.Name = user.Name;
            responseDto.Rank = user.Rank;
            responseDto.IsAdmin = user.IsAdmin;

            return responseDto;
        }
    }
}