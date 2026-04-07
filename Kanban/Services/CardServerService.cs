using System;
using Kanban.Network;
using KanbanShared.DTOs;
using KanbanShared.Messages;
using Newtonsoft.Json;

namespace Kanban.Services
{
    public class CardServerService
    {
        private readonly TcpJsonClient tcpJsonClient;

        public CardServerService()
        {
            tcpJsonClient = new TcpJsonClient("127.0.0.1", 9000);
        }

        public GetCardsResponseDto GetCards()
        {
            return SendRequest<GetCardsResponseDto>(
                "GetCardsRequest",
                new { },
                "GetCardsResponse",
                "카드 목록 변환에 실패했습니다.");
        }

        public CreateCardResponseDto CreateCard(CreateCardRequestDto requestDto)
        {
            return SendRequest<CreateCardResponseDto>(
                "CreateCardRequest",
                requestDto,
                "CreateCardResponse",
                "카드 생성 응답 변환에 실패했습니다.");
        }

        public UpdateCardResponseDto UpdateCard(UpdateCardRequestDto requestDto)
        {
            return SendRequest<UpdateCardResponseDto>(
                "UpdateCardRequest",
                requestDto,
                "UpdateCardResponse",
                "카드 수정 응답 변환에 실패했습니다.");
        }

        public DeleteCardResponseDto DeleteCard(DeleteCardRequestDto requestDto)
        {
            return SendRequest<DeleteCardResponseDto>(
                "DeleteCardRequest",
                requestDto,
                "DeleteCardResponse",
                "카드 삭제 응답 변환에 실패했습니다.");
        }

        public GetDeletedCardsResponseDto GetDeletedCards()
        {
            return SendRequest<GetDeletedCardsResponseDto>(
                "GetDeletedCardsRequest",
                new { },
                "GetDeletedCardsResponse",
                "삭제 이력 응답 변환에 실패했습니다.");
        }

        public GetCardLogsResponseDto GetCardLogs()
        {
            return SendRequest<GetCardLogsResponseDto>(
                "GetCardLogsRequest",
                new { },
                "GetCardLogsResponse",
                "로그 응답 변환에 실패했습니다.");
        }

        private TResponse SendRequest<TResponse>(
            string requestType,
            object requestDto,
            string responseType,
            string deserializeFailMessage)
            where TResponse : BasicResponseDto, new()
        {
            MessageEnvelope requestEnvelope = new MessageEnvelope();
            requestEnvelope.Type = requestType;
            requestEnvelope.JsonData = JsonConvert.SerializeObject(requestDto);

            string requestJson = JsonConvert.SerializeObject(requestEnvelope);
            string responseJson = tcpJsonClient.Send(requestJson);

            if (string.IsNullOrWhiteSpace(responseJson))
            {
                TResponse emptyResponse = new TResponse();
                emptyResponse.Success = false;
                emptyResponse.Message = "서버 응답이 비어 있습니다.";
                return emptyResponse;
            }

            MessageEnvelope responseEnvelope = JsonConvert.DeserializeObject<MessageEnvelope>(responseJson);

            if (responseEnvelope == null)
            {
                TResponse invalidResponse = new TResponse();
                invalidResponse.Success = false;
                invalidResponse.Message = "응답 형식이 올바르지 않습니다.";
                return invalidResponse;
            }

            if (responseEnvelope.Type != responseType)
            {
                TResponse errorResponse = new TResponse();
                errorResponse.Success = false;
                errorResponse.Message = "예상하지 못한 응답 타입입니다. " + responseEnvelope.Type;
                return errorResponse;
            }

            TResponse responseDto = JsonConvert.DeserializeObject<TResponse>(responseEnvelope.JsonData);

            if (responseDto == null)
            {
                TResponse failResponse = new TResponse();
                failResponse.Success = false;
                failResponse.Message = deserializeFailMessage;
                return failResponse;
            }

            return responseDto;
        }
    }
}