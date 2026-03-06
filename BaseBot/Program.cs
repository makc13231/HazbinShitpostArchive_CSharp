using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace BaseBot
{
    internal class Program
    {
        private static ITelegramBotClient botClient = new TelegramBotClient("5402718922:AAH9rd6ZQKn0OzkviuRirEBO1wnPuUyIPeY");

        static async Task Main()
        {
            var cts = new CancellationTokenSource();

            // Упрощенный запуск без именованных аргументов, если они конфликтуют
            botClient.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                new ReceiverOptions { AllowedUpdates = Array.Empty<Telegram.Bot.Types.Enums.UpdateType>() },
                cts.Token
            );

            Console.WriteLine("Бот запущен...");
            await Task.Delay(-1); // Чтобы бот не выключался сразу
        }

        static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
        {
            if (update.Message?.Text != null)
            {
                Console.WriteLine($"Сообщение: {update.Message.Text}");
                await bot.SendMessage(update.Message.Chat.Id, "Привет!", cancellationToken: ct);
            }
        }

        static Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
            return Task.CompletedTask;
        }
    }
}
