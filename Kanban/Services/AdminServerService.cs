using Kanban.Network;
using KanbanShared.DTOs;
using KanbanShared.Messages;
using Newtonsoft.Json;

namespace Kanban.Services
{
    public class AdminServerService
    {
        private readonly TcpJsonClient tcpJsonClient;

        public AdminServerService()
        {
            tcpJsonClient = new TcpJsonClient("127.0.0.1", 9000);
        }

        public PendingUsersResponseDto GetPendingUsers()
        {
            MessageEnvelope requestEnvelope = new MessageEnvelope();
            requestEnvelope.Type = "GetPendingUsersRequest";
            requestEnvelope.JsonData = JsonConvert.SerializeObject(new { });

            string requestJson = JsonConvert.SerializeObject(requestEnvelope);
            string responseJson = tcpJsonClient.Send(requestJson);

            if (string.IsNullOrWhiteSpace(responseJson))
            {
                PendingUsersResponseDto emptyResponse = new PendingUsersResponseDto();
                emptyResponse.Success = false;
                emptyResponse.Message = "서버 응답이 비어 있습니다.";

                return emptyResponse;
            }

            MessageEnvelope responseEnvelope = JsonConvert.DeserializeObject<MessageEnvelope>(responseJson);

            if (responseEnvelope == null)
            {
                PendingUsersResponseDto invalidResponse = new PendingUsersResponseDto();
                invalidResponse.Success = false;
                invalidResponse.Message = "응답 형식이 올바르지 않습니다.";

                return invalidResponse;
            }

            if (responseEnvelope.Type != "GetPendingUsersResponse")
            {
                PendingUsersResponseDto errorResponse = new PendingUsersResponseDto();
                errorResponse.Success = false;
                errorResponse.Message = "예상하지 못한 응답 타입입니다. " + responseEnvelope.Type;

                return errorResponse;
            }

            PendingUsersResponseDto responseDto = JsonConvert.DeserializeObject<PendingUsersResponseDto>(responseEnvelope.JsonData);

            if (responseDto == null)
            {
                PendingUsersResponseDto failResponse = new PendingUsersResponseDto();
                failResponse.Success = false;
                failResponse.Message = "승인 대기 사용자 응답 변환에 실패했습니다.";

                return failResponse;
            }

            return responseDto;
        }

        public BasicResponseDto ApproveUser(ApproveUserRequestDto requestDto)
        {
            MessageEnvelope requestEnvelope = new MessageEnvelope();
            requestEnvelope.Type = "ApproveUserRequest";
            requestEnvelope.JsonData = JsonConvert.SerializeObject(requestDto);

            string requestJson = JsonConvert.SerializeObject(requestEnvelope);
            string responseJson = tcpJsonClient.Send(requestJson);

            if (string.IsNullOrWhiteSpace(responseJson))
            {
                BasicResponseDto emptyResponse = new BasicResponseDto();
                emptyResponse.Success = false;
                emptyResponse.Message = "서버 응답이 비어 있습니다.";

                return emptyResponse;
            }

            MessageEnvelope responseEnvelope = JsonConvert.DeserializeObject<MessageEnvelope>(responseJson);

            if (responseEnvelope == null)
            {
                BasicResponseDto invalidResponse = new BasicResponseDto();
                invalidResponse.Success = false;
                invalidResponse.Message = "응답 형식이 올바르지 않습니다.";

                return invalidResponse;
            }

            if (responseEnvelope.Type != "ApproveUserResponse")
            {
                BasicResponseDto errorResponse = new BasicResponseDto();
                errorResponse.Success = false;
                errorResponse.Message = "예상하지 못한 응답 타입입니다. " + responseEnvelope.Type;

                return errorResponse;
            }

            BasicResponseDto responseDto = JsonConvert.DeserializeObject<BasicResponseDto>(responseEnvelope.JsonData);

            if (responseDto == null)
            {
                BasicResponseDto failResponse = new BasicResponseDto();
                failResponse.Success = false;
                failResponse.Message = "승인 응답 변환에 실패했습니다.";

                return failResponse;
            }

            return responseDto;
        }
    }
}