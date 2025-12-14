# Flexible Test Modes (Headless / Visible)

This infrastructure allows you to run the same UI tests in either **headless** (invisible) or **visible** mode using the `AVALONIA_TEST_UI_MODE` environment variable.

## Why Use This?

- 🚀 **CI/CD**: Run tests headless for fast, automated testing
- 👁️ **Debugging**: Run tests visible to see what's happening visually  
- 🎯 **Flexibility**: Switch modes without changing test code
- 🔒 **Safety**: Tests run sequentially to avoid conflicts

## Quick Start

### Default Mode (Headless)

By default, all tests using `UiTestBase` run in headless mode:

```bash
dotnet test --filter "FullyQualifiedName~FlexibleModeTests"
```

### Visible Mode

Set the environment variable to see windows during testing:

**Windows (CMD):**
```cmd
set AVALONIA_TEST_UI_MODE=Visible
dotnet test --filter "FullyQualifiedName~FlexibleModeTests"
```

**Windows (PowerShell):**
```powershell
$env:AVALONIA_TEST_UI_MODE="Visible"
dotnet test --filter "FullyQualifiedName~FlexibleModeTests"
```

**Linux/macOS:**
```bash
export AVALONIA_TEST_UI_MODE=Visible
dotnet test --filter "FullyQualifiedName~FlexibleModeTests"
```

## Usage Examples

### 1. Flexible Mode Test (Default)

Test adapts to environment variable:

```csharp
using SampleApp.Tests.Headless.Infrastructure;
using Avalonia.HeadlessTestKit;
using Xunit;

public class MyTests : UiTestBase
{
    [Fact]
    public void MyTest()
    {
        // Window will be visible or headless based on env var
        var window = new MainWindow { DataContext = new MainWindowViewModel() };
        window.Show();
        
        var ui = new Ui(window);
        ui.Click("myButton");
        ui.AssertText("myLabel", "Expected");
    }
}
```

Run headless (default):
```bash
dotnet test --filter "FullyQualifiedName~MyTests.MyTest"
```

Run visible:
```bash
set AVALONIA_TEST_UI_MODE=Visible
dotnet test --filter "FullyQualifiedName~MyTests.MyTest"
```

## Best Practices

###  During Development (Headless)

Keep `.UseHeadless()` enabled for:
- Fast test execution
- Continuous testing while coding
- TDD workflows

### 🐛 When Debugging UI Issues (Visible)

Comment out `.UseHeadless()` temporarily:
- Visual verification of layouts
- Inspecting actual rendering
- Understanding test failures
- Checking animations/transitions

### 🔄 Before Committing

**Always restore headless mode** before committing:
```csharp
.UseHeadless(new AvaloniaHeadlessPlatformOptions
{
    UseHeadlessDrawing = false
})
```

This ensures CI/CD runs smoothly!

## CI/CD Configuration

Your CI/CD pipeline should always use headless mode (the default):

**GitHub Actions:**
```yaml
- name: Run Tests
  run: dotnet test
  # No special configuration needed - headless is default
```

**Azure DevOps:**
```yaml
- task: DotNetCoreCLI@2
  displayName: 'Run Tests'
  inputs:
    command: 'test'
  # Default headless mode
```

## Troubleshooting

### Issue: Tests still run headless after commenting out `.UseHeadless()`

**Solution:** Clean and rebuild:
```bash
dotnet clean
dotnet build
dotnet test
```

### Issue: Windows appear but close immediately

This is normal! Tests execute quickly. To slow down for visual inspection, add delays in your test:

```csharp
[AvaloniaFact]
public void VisualInspectionTest()
{
    var window = new MainWindow { DataContext = new MainWindowViewModel() };
    window.Show();
    
    var ui = new Ui(window);
    ui.Click("button");
    
    // Add delay for visual inspection (visible mode only)
    Thread.Sleep(2000); // Wait 2 seconds
    
    ui.AssertText("label", "Expected");
}
```

### Issue: Need to run specific test visible but others headless

Create a separate test project or test class, and use different `AvaloniaTestApplication` configurations. But generally, it's easier to just temporarily switch the mode in the main configuration.

## Comparison

| Aspect | Headless Mode | Visible Mode |
|--------|---------------|--------------|
| **Speed** | Fast (100-200ms/test) | Slower (500ms-2s/test) |
| **Visual Feedback** | None | Full |
| **CI/CD** | Perfect | Not recommended |
| **Debugging** | Limited | Excellent |
| **Screen Required** | No | Yes |
| **Configuration** | Default | Comment `.UseHeadless()` |

## Summary

✅ **Headless (default)**: Fast, automated, perfect for CI/CD  
✅ **Visible (debug)**: Comment out `.UseHeadless()` line  
✅ **No test code changes**: Same tests work in both modes  
✅ **Easy switch**: One line comment/uncomment  
✅ **Remember**: Always commit with headless mode enabled
