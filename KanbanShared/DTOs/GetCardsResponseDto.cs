using System.Collections.Generic;

namespace KanbanShared.DTOs
{
    public class GetCardsResponseDto : BasicResponseDto
    {
        public List<CardDto> Cards { get; set; }
    }
}