namespace KanbanShared.Messages
{
    public class MessageEnvelope
    {
        public string Type { get; set; } //어떤 타입인지 판단
        public string JsonData { get; set; } //실제 데이터 본문
    }
}