using System.Collections.Generic;
using KanbanServer.Models;
using KanbanServer.Repositories;
using KanbanShared.DTOs;

namespace KanbanServer.Services
{
    public class CardService
    {
        private readonly CardRepository cardRepository;
        private readonly CardLogRepository cardLogRepository;

        public CardService()
        {
            cardRepository = new CardRepository();
            cardLogRepository = new CardLogRepository();
        }

        public GetCardsResponseDto GetCards()
        {
            GetCardsResponseDto responseDto = new GetCardsResponseDto();
            List<CardModel> cardModels = cardRepository.GetCards();
            List<CardDto> cards = new List<CardDto>();

            foreach (CardModel cardModel in cardModels)
            {
                cards.Add(CreateCardDto(cardModel));
            }

            responseDto.Success = true;
            responseDto.Message = "카드 목록 조회 성공";
            responseDto.Cards = cards;

            return responseDto;
        }

        public CreateCardResponseDto CreateCard(CreateCardRequestDto requestDto)
        {
            CreateCardResponseDto responseDto = new CreateCardResponseDto();

            if (requestDto == null)
            {
                responseDto.Success = false;
                responseDto.Message = "카드 생성 요청 데이터가 없습니다.";
                return responseDto;
            }

            if (string.IsNullOrWhiteSpace(requestDto.Title))
            {
                responseDto.Success = false;
                responseDto.Message = "제목을 입력해주세요.";
                return responseDto;
            }

            CardModel card = new CardModel();
            card.Title = requestDto.Title;
            card.Description = requestDto.Description;
            card.Assignee = requestDto.Assignee;
            card.Status = requestDto.Status;
            card.StartDate = requestDto.StartDate;
            card.DueDate = requestDto.DueDate;
            card.TagsText = requestDto.TagsText;
            card.AuthorUserId = requestDto.AuthorUserId;
            card.AuthorName = requestDto.AuthorName;
            card.AuthorRank = requestDto.AuthorRank;

            int createdCardId = cardRepository.Insert(card);

            cardLogRepository.Insert(
                createdCardId,
                card.Title,
                "CREATE",
                null,
                (int)card.Status,
                "카드 생성: " + card.Title);

            responseDto.Success = true;
            responseDto.Message = "카드 생성 성공";
            responseDto.CreatedCardId = createdCardId;

            return responseDto;
        }

        public UpdateCardResponseDto UpdateCard(UpdateCardRequestDto requestDto)
        {
            UpdateCardResponseDto responseDto = new UpdateCardResponseDto();

            if (requestDto == null)
            {
                responseDto.Success = false;
                responseDto.Message = "카드 수정 요청 데이터가 없습니다.";
                return responseDto;
            }

            if (requestDto.Id <= 0)
            {
                responseDto.Success = false;
                responseDto.Message = "카드 ID가 올바르지 않습니다.";
                return responseDto;
            }

            if (string.IsNullOrWhiteSpace(requestDto.Title))
            {
                responseDto.Success = false;
                responseDto.Message = "제목을 입력해주세요.";
                return responseDto;
            }

            CardModel card = cardRepository.GetById(requestDto.Id);

            if (card == null)
            {
                responseDto.Success = false;
                responseDto.Message = "카드를 찾을 수 없습니다.";
                return responseDto;
            }

            bool allowed = PermissionService.CanEditCard(
                requestDto.RequestIsAdmin,
                requestDto.RequestUserRank,
                card.AuthorRank);

            if (allowed == false)
            {
                responseDto.Success = false;
                responseDto.Message = "수정 권한이 없습니다.";
                return responseDto;
            }

            int beforeStatus = (int)card.Status;

            card.Title = requestDto.Title;
            card.Description = requestDto.Description;
            card.Assignee = requestDto.Assignee;
            card.Status = requestDto.Status;
            card.StartDate = requestDto.StartDate;
            card.DueDate = requestDto.DueDate;
            card.TagsText = requestDto.TagsText;

            cardRepository.Update(card);

            cardLogRepository.Insert(
                card.Id,
                card.Title,
                "UPDATE",
                beforeStatus,
                (int)card.Status,
                "카드 수정: " + card.Title);

            responseDto.Success = true;
            responseDto.Message = "카드 수정 성공";

            return responseDto;
        }

        public DeleteCardResponseDto DeleteCard(DeleteCardRequestDto requestDto)
        {
            DeleteCardResponseDto responseDto = new DeleteCardResponseDto();

            if (requestDto == null)
            {
                responseDto.Success = false;
                responseDto.Message = "카드 삭제 요청 데이터가 없습니다.";
                return responseDto;
            }

            if (requestDto.Id <= 0)
            {
                responseDto.Success = false;
                responseDto.Message = "카드 ID가 올바르지 않습니다.";
                return responseDto;
            }

            CardModel card = cardRepository.GetById(requestDto.Id);

            if (card == null)
            {
                responseDto.Success = false;
                responseDto.Message = "카드를 찾을 수 없습니다.";
                return responseDto;
            }

            bool allowed = PermissionService.CanEditCard(
                requestDto.RequestIsAdmin,
                requestDto.RequestUserRank,
                card.AuthorRank);

            if (allowed == false)
            {
                responseDto.Success = false;
                responseDto.Message = "삭제 권한이 없습니다.";
                return responseDto;
            }

            cardRepository.Delete(requestDto.Id);

            cardLogRepository.Insert(
                card.Id,
                card.Title,
                "DELETE",
                (int)card.Status,
                null,
                "카드 삭제: " + card.Title);

            responseDto.Success = true;
            responseDto.Message = "카드 삭제 성공";

            return responseDto;
        }

        public GetDeletedCardsResponseDto GetDeletedCards()
        {
            GetDeletedCardsResponseDto responseDto = new GetDeletedCardsResponseDto();
            List<CardModel> cardModels = cardRepository.GetDeletedCards();
            List<CardDto> cards = new List<CardDto>();

            foreach (CardModel cardModel in cardModels)
            {
                cards.Add(CreateCardDto(cardModel));
            }

            responseDto.Success = true;
            responseDto.Message = "삭제 이력 조회 성공";
            responseDto.Cards = cards;

            return responseDto;
        }

        public GetCardLogsResponseDto GetCardLogs()
        {
            GetCardLogsResponseDto responseDto = new GetCardLogsResponseDto();
            List<CardLogModel> logModels = cardLogRepository.GetLogs(300);
            List<CardLogDto> logs = new List<CardLogDto>();

            foreach (CardLogModel logModel in logModels)
            {
                CardLogDto logDto = new CardLogDto();
                logDto.Id = logModel.Id;
                logDto.CardId = logModel.CardId;
                logDto.Title = logModel.Title;
                logDto.Action = logModel.Action;
                logDto.FromStatus = logModel.FromStatus;
                logDto.ToStatus = logModel.ToStatus;
                logDto.Message = logModel.Message;
                logDto.CreatedAt = logModel.CreatedAt;

                logs.Add(logDto);
            }

            responseDto.Success = true;
            responseDto.Message = "로그 조회 성공";
            responseDto.Logs = logs;

            return responseDto;
        }

        public int DeleteExpiredDeletedCards()
        {
            int deletedCount = cardRepository.DeleteExpiredDeletedCards();
            return deletedCount;
        }

        private CardDto CreateCardDto(CardModel cardModel)
        {
            CardDto cardDto = new CardDto();
            cardDto.Id = cardModel.Id;
            cardDto.Title = cardModel.Title;
            cardDto.Description = cardModel.Description;
            cardDto.Assignee = cardModel.Assignee;
            cardDto.Status = cardModel.Status;
            cardDto.StartDate = cardModel.StartDate;
            cardDto.DueDate = cardModel.DueDate;
            cardDto.TagsText = cardModel.TagsText;
            cardDto.AuthorUserId = cardModel.AuthorUserId;
            cardDto.AuthorName = cardModel.AuthorName;
            cardDto.AuthorRank = cardModel.AuthorRank;

            return cardDto;
        }
    }
}