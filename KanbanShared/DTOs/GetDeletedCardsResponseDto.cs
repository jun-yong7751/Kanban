using System.Collections.Generic;

namespace KanbanShared.DTOs
{
    public class GetDeletedCardsResponseDto : BasicResponseDto
    {
        public List<CardDto> Cards { get; set; }
    }
}