using KanbanServer.Services;
using KanbanShared.DTOs;
using KanbanShared.Messages;
using Newtonsoft.Json;

namespace KanbanServer.Handlers
{
    public class MessageHandler
    {
        private readonly AuthService authService;
        private readonly AdminService adminService;
        private readonly CardService cardService;

        public MessageHandler()
        {
            authService = new AuthService();
            adminService = new AdminService();
            cardService = new CardService();
        }

        public string Handle(string requestJson)
        {
            MessageEnvelope requestEnvelope = JsonConvert.DeserializeObject<MessageEnvelope>(requestJson);

            if (requestEnvelope == null)
                return CreateErrorResponse("잘못된 요청입니다.");

            if (requestEnvelope.Type == "Ping")
                return CreatePingResponse();

            if (requestEnvelope.Type == "RegisterRequest")
                return HandleRegisterRequest(requestEnvelope);

            if (requestEnvelope.Type == "LoginRequest")
                return HandleLoginRequest(requestEnvelope);

            if (requestEnvelope.Type == "GetPendingUsersRequest")
                return HandleGetPendingUsersRequest();

            if (requestEnvelope.Type == "ApproveUserRequest")
                return HandleApproveUserRequest(requestEnvelope);

            if (requestEnvelope.Type == "GetCardsRequest")
                return HandleGetCardsRequest();

            if (requestEnvelope.Type == "CreateCardRequest")
                return HandleCreateCardRequest(requestEnvelope);

            if (requestEnvelope.Type == "UpdateCardRequest")
                return HandleUpdateCardRequest(requestEnvelope);

            if (requestEnvelope.Type == "DeleteCardRequest")
                return HandleDeleteCardRequest(requestEnvelope);

            if (requestEnvelope.Type == "GetDeletedCardsRequest")
                return HandleGetDeletedCardsRequest();

            if (requestEnvelope.Type == "GetCardLogsRequest")
                return HandleGetCardLogsRequest();

            return CreateErrorResponse("알 수 없는 요청 타입입니다.");
        }

        private string HandleRegisterRequest(MessageEnvelope requestEnvelope)
        {
            RegisterRequestDto requestDto = JsonConvert.DeserializeObject<RegisterRequestDto>(requestEnvelope.JsonData);
            string resultMessage = authService.Register(requestDto);

            BasicResponseDto responseDto = new BasicResponseDto();

            if (resultMessage == "회원가입 요청이 정상적으로 접수되었습니다.")
            {
                responseDto.Success = true;
                responseDto.Message = resultMessage;
            }
            else
            {
                responseDto.Success = false;
                responseDto.Message = resultMessage;
            }

            return CreateResponse("RegisterResponse", responseDto);
        }

        private string HandleLoginRequest(MessageEnvelope requestEnvelope)
        {
            LoginRequestDto requestDto = JsonConvert.DeserializeObject<LoginRequestDto>(requestEnvelope.JsonData);
            LoginResponseDto responseDto = authService.Login(requestDto);

            return CreateResponse("LoginResponse", responseDto);
        }

        private string HandleGetPendingUsersRequest()
        {
            PendingUsersResponseDto responseDto = adminService.GetPendingUsers();

            return CreateResponse("GetPendingUsersResponse", responseDto);
        }

        private string HandleApproveUserRequest(MessageEnvelope requestEnvelope)
        {
            ApproveUserRequestDto requestDto = JsonConvert.DeserializeObject<ApproveUserRequestDto>(requestEnvelope.JsonData);
            BasicResponseDto responseDto = adminService.ApproveUser(requestDto);

            return CreateResponse("ApproveUserResponse", responseDto);
        }

        private string HandleGetCardsRequest()
        {
            GetCardsResponseDto responseDto = cardService.GetCards();

            return CreateResponse("GetCardsResponse", responseDto);
        }

        private string HandleCreateCardRequest(MessageEnvelope requestEnvelope)
        {
            CreateCardRequestDto requestDto = JsonConvert.DeserializeObject<CreateCardRequestDto>(requestEnvelope.JsonData);
            CreateCardResponseDto responseDto = cardService.CreateCard(requestDto);

            return CreateResponse("CreateCardResponse", responseDto);
        }

        private string HandleUpdateCardRequest(MessageEnvelope requestEnvelope)
        {
            UpdateCardRequestDto requestDto = JsonConvert.DeserializeObject<UpdateCardRequestDto>(requestEnvelope.JsonData);
            UpdateCardResponseDto responseDto = cardService.UpdateCard(requestDto);

            return CreateResponse("UpdateCardResponse", responseDto);
        }

        private string HandleDeleteCardRequest(MessageEnvelope requestEnvelope)
        {
            DeleteCardRequestDto requestDto = JsonConvert.DeserializeObject<DeleteCardRequestDto>(requestEnvelope.JsonData);
            DeleteCardResponseDto responseDto = cardService.DeleteCard(requestDto);

            return CreateResponse("DeleteCardResponse", responseDto);
        }

        private string HandleGetDeletedCardsRequest()
        {
            GetDeletedCardsResponseDto responseDto = cardService.GetDeletedCards();

            return CreateResponse("GetDeletedCardsResponse", responseDto);
        }

        private string CreatePingResponse()
        {
            BasicResponseDto responseDto = new BasicResponseDto();
            responseDto.Success = true;
            responseDto.Message = "Pong";

            return CreateResponse("PingResponse", responseDto);
        }

        private string CreateErrorResponse(string message)
        {
            BasicResponseDto responseDto = new BasicResponseDto();
            responseDto.Success = false;
            responseDto.Message = message;

            return CreateResponse("ErrorResponse", responseDto);
        }

        private string CreateResponse(string responseType, object responseDto)
        {
            MessageEnvelope responseEnvelope = new MessageEnvelope();
            responseEnvelope.Type = responseType;
            responseEnvelope.JsonData = JsonConvert.SerializeObject(responseDto);

            return JsonConvert.SerializeObject(responseEnvelope);
        }

        private string HandleGetCardLogsRequest()
        {
            GetCardLogsResponseDto responseDto = cardService.GetCardLogs();

            return CreateResponse("GetCardLogsResponse", responseDto);
        }
    }
}