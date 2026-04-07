using System.Collections.Generic;

namespace KanbanShared.DTOs
{
    public class GetCardLogsResponseDto : BasicResponseDto
    {
        public List<CardLogDto> Logs { get; set; }
    }
}