using Avalonia.HeadlessTestKit;
using Avalonia.VisualTree;
using SampleApp.Tests.Headless.Infrastructure;
using Xunit;

namespace SampleApp.Tests.Headless.Flexible;

/// <summary>
/// Пример теста, который можно запускать как в headless, так и в видимом режиме.
/// По умолчанию использует headless режим.
/// Для запуска в видимом режиме установите переменную окружения:
/// set AVALONIA_TEST_UI_MODE=Visible
/// dotnet test
/// </summary>
public class FlexibleModeTests : UiTestBase
{
    [Fact]
    public void BasicControls_SubmitForm_ShowsSuccessMessage()
    {
        // Arrange - Создаём окно с DataContext
        var window = new SampleApp.Views.MainWindow
        {
            DataContext = new SampleApp.ViewModels.MainWindowViewModel()
        };
        
        // В Visible режиме окно будет показано на экране
        // В Headless режиме окно невидимо
        window.Show();
        
        var ui = new Ui(window);

        // Act - Заполняем форму
        ui.Click("basic_usernameField");
        ui.TypeText("basic_usernameField", "testuser");
        
        ui.Click("basic_passwordField");
        ui.TypeText("basic_passwordField", "password123");
        
        ui.SelectItem("basic_countryCombo", "Canada");
        
        ui.Click("basic_submitButton");

        // Assert - Проверяем результат
        ui.AssertText("basic_statusLabel", "Form submitted successfully");
    }

    [Fact]
    public void InteractiveControls_CounterButton_IncrementsCorrectly()
    {
        // Arrange
        var window = new SampleApp.Views.MainWindow
        {
            DataContext = new SampleApp.ViewModels.MainWindowViewModel()
        };
        window.Show();
        
        var ui = new Ui(window);
        
        // Navigate to Interactive Controls tab (index 2)
        NavigateToTab(window, 2);

        // Act - Кликаем кнопку счётчика несколько раз
        ui.AssertText("interactive_counterDisplay", "Click Count: 0");
        
        ui.Click("interactive_counterButton");
        ui.AssertText("interactive_counterDisplay", "Click Count: 1");
        
        ui.Click("interactive_counterButton");
        ui.AssertText("interactive_counterDisplay", "Click Count: 2");
        
        ui.Click("interactive_counterButton");
        ui.AssertText("interactive_counterDisplay", "Click Count: 3");
    }

    private void NavigateToTab(Avalonia.Controls.Window window, int tabIndex)
    {
        var tabControl = window.FindDescendantOfType<Avalonia.Controls.TabControl>();
        if (tabControl != null)
        {
            tabControl.SelectedIndex = tabIndex;
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            System.Threading.Thread.Sleep(100);
        }
    }
}

/// <summary>
/// Пример теста, который ВСЕГДА запускается в видимом режиме,
/// независимо от переменной окружения.
/// </summary>
public class AlwaysVisibleTests : UiTestBase
{
    // Переопределяем режим - всегда Visible
    protected override TestUiMode GetTestUiMode() => TestUiMode.Visible;

    [Fact(Skip = "Этот тест показывает окно - запускать только вручную для визуальной проверки")]
    public void VisibleMode_Login_CanSeeTheWindow()
    {
        // Этот тест ВСЕГДА покажет окно на экране
        var window = new SampleApp.Views.MainWindow
        {
            DataContext = new SampleApp.ViewModels.MainWindowViewModel()
        };
        window.Show();
        
        var ui = new Ui(window);
        
        // Navigate to Original Login tab (index 4)
        var tabControl = window.FindDescendantOfType<Avalonia.Controls.TabControl>();
        if (tabControl != null)
        {
            tabControl.SelectedIndex = 4;
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            System.Threading.Thread.Sleep(100);
        }

        // Perform login
        ui.Click("usernameField");
        ui.TypeText("usernameField", "admin");
        
        ui.Click("passwordField");
        ui.TypeText("passwordField", "secret");
        
        ui.Click("loginButton");
        
        ui.AssertText("statusLabel", "Login successful");
        
        // В видимом режиме можно добавить паузу для визуальной проверки
        System.Threading.Thread.Sleep(2000); // Пауза 2 секунды для просмотра
    }
}

/// <summary>
/// Пример теста, который ВСЕГДА запускается в headless режиме,
/// независимо от переменной окружения (подходит для CI/CD).
/// </summary>
public class AlwaysHeadlessTests : UiTestBase
{
    // Переопределяем режим - всегда Headless
    protected override TestUiMode GetTestUiMode() => TestUiMode.Headless;

    [Fact]
    public void HeadlessMode_FastExecution_NoVisibleWindow()
    {
        // Этот тест НИКОГДА не покажет окно, даже если установлена переменная окружения
        var window = new SampleApp.Views.MainWindow
        {
            DataContext = new SampleApp.ViewModels.MainWindowViewModel()
        };
        window.Show();
        
        var ui = new Ui(window);

        // Быстрая проверка базовой функциональности
        ui.AssertText("basic_statusLabel", "Form ready");
    }
}
