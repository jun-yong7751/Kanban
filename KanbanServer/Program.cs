using System;
using KanbanServer.Network;
using KanbanServer.Services;

namespace KanbanServer
{
    internal class Program
    {
        static void Main()
        {
            try
            {
                CardService cardService = new CardService();
                int deletedCount = cardService.DeleteExpiredDeletedCards();

                Console.WriteLine($"3개월 지난 삭제 카드 정리 완료 : {deletedCount}건");

                TcpJsonServer server = new TcpJsonServer(9000);// 9000포트로 서버 대기
                server.Start(); //여기서 서버 시작
            }
            catch (Exception ex)
            {
                Console.WriteLine($"서버 실행 오류 : {ex.Message}");
            }

            Console.WriteLine("아무 키나 누르면 종료됩니다.");
            Console.ReadKey();
        }
    }
}