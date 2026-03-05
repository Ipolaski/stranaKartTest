using Microsoft.EntityFrameworkCore;

using StranaKart.Domain.Entities;
using StranaKart.Infrastructure.Data;

using System.Text.Json;

namespace StranaKart.Services
{
    public class TerminalImportWorker : BackgroundService
    {
        private readonly ILogger<TerminalImportWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _filePath;
        private readonly TimeZoneInfo _mskTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
        public TerminalImportWorker(ILogger<TerminalImportWorker> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _filePath = Path.Combine(AppContext.BaseDirectory, "files", "terminals.json");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Сервис импорта терминалов запущен.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var delay = CalculateDelayUntilNextRun();
                    _logger.LogInformation("Следующий запуск запланирован через {Delay}", delay);

                    // Ожидаем наступления 02:00 MSK или сигнала остановки
                    await Task.Delay(delay, stoppingToken);

                    // Запускаем импорт
                    await RunImportAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // Graceful shutdown
                    _logger.LogInformation("Выполняется штатная остановка сервиса...");
                    break;
                }
                catch (Exception ex)
                {
                    // Обработка ошибок без краха сервиса
                    _logger.LogError(ex, "Критическая ошибка в цикле импорта терминалов: {Exception}", ex.Message);

                    // Ждем немного перед повторной попыткой, чтобы не спамить в логи
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        private TimeSpan CalculateDelayUntilNextRun()
        {
            var nowUtcUnhandled = DateTimeOffset.UtcNow;
            var nowMsk = TimeZoneInfo.ConvertTime(nowUtcUnhandled, _mskTimeZone);

            var nextRunDateMsk = nowMsk.Date;
            var runTime = new TimeSpan(2, 0, 0); // 02:00

            var nextRunMsk = nextRunDateMsk.Add(runTime);

            // Если 2 часа ночи уже прошло, планируем на следующий день
            if (nowMsk > nextRunMsk)
            {
                nextRunMsk = nextRunMsk.AddDays(1);
            }

            return nextRunMsk - nowMsk;
        }

        private async Task RunImportAsync(CancellationToken stoppingToken)
        {
            if (!File.Exists(_filePath))
            {
                _logger.LogWarning("Файл не найден по пути: {FilePath}", _filePath);
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                using var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var offices = await JsonSerializer.DeserializeAsync<List<Office>>(fileStream, options, stoppingToken);

                if (offices == null || offices.Count == 0)
                {
                    _logger.LogWarning("JSON пуст или не удалось десериализовать.");
                    return;
                }

                _logger.LogInformation("Загружено {Count} терминалов из JSON", offices.Count);

                using var transaction = await dbContext.Database.BeginTransactionAsync(stoppingToken);

                var oldCount = await dbContext.Offices.ExecuteDeleteAsync(stoppingToken);
                _logger.LogInformation("Удалено {OldCount} старых записей", oldCount);

                await dbContext.Offices.AddRangeAsync(offices, stoppingToken);
                await dbContext.SaveChangesAsync(stoppingToken);
                await transaction.CommitAsync(stoppingToken);

                _logger.LogInformation("Сохранено {NewCount} новых терминалов", offices.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка импорта: {Exception}", ex.Message);
                throw;
            }
        }
    }
}
