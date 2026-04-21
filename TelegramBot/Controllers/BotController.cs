using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using TelegramBot.Services;

namespace TelegramBot.Controllers
{
    [ApiController]
    [Route("api/bot")]
    public class BotController : ControllerBase
    {
        private readonly CommandService _commandService;

        public BotController(CommandService commandService)
        {
            _commandService = commandService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Bot is running...");
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> PostAsync(Update update)
        {
            Console.WriteLine("Update received");

            try
            {
                if (update.Message == null)
                {
                    Console.WriteLine("Message is null");
                    return Ok();
                }

                Console.WriteLine($"Text: {update.Message.Text}");

                await _commandService.HandleAsync(update.Message);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return Ok();
            }
        }
    }
}