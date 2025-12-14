using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Xunit;

namespace SampleApp.Tests.Headless.Infrastructure;

/// <summary>
/// Режим запуска UI в тестах.
/// </summary>
public enum TestUiMode
{
    Headless,
    Visible
}

/// <summary>
/// Глобальный выбор режима: по умолчанию Headless,
/// но можно переключить переменной окружения AVALONIA_TEST_UI_MODE=Visible.
/// </summary>
public static class UiTestMode
{
    public const string EnvVarName = "AVALONIA_TEST_UI_MODE";

    public static TestUiMode Current
    {
        get
        {
            var value = Environment.GetEnvironmentVariable(EnvVarName);
            if (string.Equals(value, "Visible", StringComparison.OrdinalIgnoreCase))
                return TestUiMode.Visible;

            return TestUiMode.Headless;
        }
    }
}

/// <summary>
/// Коллекция UI-тестов для xUnit, в которой отключён параллелизм.
/// Все тесты, наследующие UiTestBase, должны быть в этой коллекции.
/// </summary>
[CollectionDefinition("UiTests", DisableParallelization = true)]
public class UiTestsCollection
{
    // Тело пустое. Атрибуты на уровне коллекции — всё, что нужно xUnit.
}

/// <summary>
/// Базовый класс для UI-тестов Avalonia.
/// Инициализирует Avalonia один раз для всех тестов в нужном режиме.
/// </summary>
[Collection("UiTests")]
public abstract class UiTestBase : IAsyncLifetime
{
    private static int _isInitialized = 0;
    private static TestUiMode _mode;

    /// <summary>
    /// Можно переопределить в наследнике, если нужно жёстко зафиксировать режим
    /// (например, конкретный тест только headless или только visible).
    /// По умолчанию берётся UiTestMode.Current (env var).
    /// </summary>
    protected virtual TestUiMode GetTestUiMode() => UiTestMode.Current;

    public Task InitializeAsync()
    {
        // Инициализируем Avalonia только один раз
        if (Interlocked.CompareExchange(ref _isInitialized, 1, 0) == 0)
        {
            _mode = GetTestUiMode();
            
            var builder = AppBuilder.Configure<SampleApp.App>
()
                .UsePlatformDetect();

            switch (_mode)
            {
                case TestUiMode.Headless:
                    builder = builder.UseHeadless(new AvaloniaHeadlessPlatformOptions
                    {
                        UseHeadlessDrawing = false
                    });
                    break;

                case TestUiMode.Visible:
                    // Ничего делать не нужно - UsePlatformDetect уже вызван
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_mode), _mode, null);
            }

            builder.LogToTrace().SetupWithoutStarting();
        }

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        // Каждый тест очищает свои ресурсы
        return Task.CompletedTask;
    }
}
