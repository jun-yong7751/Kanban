using KanbanServer.Models;
using KanbanServer.Repositories;
using KanbanShared.DTOs;
using System.Collections.Generic;

namespace KanbanServer.Services
{
    public class AdminService
    {
        private readonly UserRepository userRepository;

        public AdminService()
        {
            userRepository = new UserRepository();
        }

        public PendingUsersResponseDto GetPendingUsers()
        {
            PendingUsersResponseDto responseDto = new PendingUsersResponseDto();
            List<UserModel> userModels = userRepository.GetPendingUsers();
            List<PendingUserDto> users = new List<PendingUserDto>();

            foreach (UserModel userModel in userModels)
            {
                PendingUserDto userDto = new PendingUserDto();
                userDto.Id = userModel.Id;
                userDto.UserId = userModel.UserId;
                userDto.Name = userModel.Name;
                userDto.Rank = userModel.Rank;
                userDto.IsApproved = userModel.IsApproved;
                userDto.IsAdmin = userModel.IsAdmin;

                users.Add(userDto);
            }

            responseDto.Success = true;
            responseDto.Message = "승인 대기 사용자 조회 성공";
            responseDto.Users = users;

            return responseDto;
        }

        public BasicResponseDto ApproveUser(ApproveUserRequestDto requestDto)
        {
            BasicResponseDto responseDto = new BasicResponseDto();

            if (requestDto == null)
            {
                responseDto.Success = false;
                responseDto.Message = "승인 요청 데이터가 없습니다.";
                return responseDto;
            }

            if (requestDto.Id <= 0)
            {
                responseDto.Success = false;
                responseDto.Message = "사용자 ID가 올바르지 않습니다.";
                return responseDto;
            }

            UserModel user = userRepository.GetById(requestDto.Id);

            if (user == null)
            {
                responseDto.Success = false;
                responseDto.Message = "사용자를 찾을 수 없습니다.";
                return responseDto;
            }

            userRepository.ApproveUser(requestDto.Id, requestDto.Rank, requestDto.IsAdmin);

            responseDto.Success = true;
            responseDto.Message = "사용자 승인 완료";

            return responseDto;
        }
    }
}