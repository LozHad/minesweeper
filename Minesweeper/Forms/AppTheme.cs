namespace Minesweeper.Forms;

internal sealed record ThemePalette(
    Color Main,
    Color Panel,
    Color Input,
    Color Accent,
    Color Text,
    Color MutedText,
    Color Hover);

internal static class AppTheme
{
    private static readonly string[] themeNames =
    {
        "Неоновая",
        "Светлая",
        "Тёмная",
        "Windows 95"
    };

    private static readonly string settingsDirectory =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Minesweeper");

    private static readonly string settingsFile =
        Path.Combine(settingsDirectory, "settings.json");

    private static string currentTheme = LoadThemeName();

    public static string CurrentTheme => currentTheme;
    public static string[] ThemeNames => themeNames;

    public static ThemePalette Current => currentTheme switch
    {
        "Неоновая" => new ThemePalette(
            Color.FromArgb(8, 10, 25),
            Color.FromArgb(25, 30, 55),
            Color.FromArgb(15, 20, 40),
            Color.FromArgb(0, 255, 220),
            Color.White,
            Color.FromArgb(210, 220, 240),
            Color.FromArgb(65, 45, 115)),

        "Светлая" => new ThemePalette(
            Color.FromArgb(225, 232, 242),
            Color.White,
            Color.FromArgb(245, 248, 255),
            Color.FromArgb(0, 65, 150),
            Color.FromArgb(10, 15, 30),
            Color.FromArgb(65, 75, 95),
            Color.FromArgb(185, 210, 245)),

        "Тёмная" => new ThemePalette(
            Color.FromArgb(18, 20, 27),
            Color.FromArgb(38, 43, 55),
            Color.FromArgb(27, 32, 43),
            Color.FromArgb(75, 175, 255),
            Color.White,
            Color.FromArgb(195, 205, 225),
            Color.FromArgb(55, 85, 125)),

        // Классическая тема Windows 95
        _ => new ThemePalette(
            Color.FromArgb(0, 128, 128),
            Color.FromArgb(192, 192, 192),
            Color.White,
            Color.FromArgb(0, 0, 128),
            Color.Black,
            Color.FromArgb(55, 55, 55),
            Color.FromArgb(170, 170, 170))
    };

    public static Color Main => Current.Main;
    public static Color Panel => Current.Panel;
    public static Color Input => Current.Input;
    public static Color Accent => Current.Accent;
    public static Color Text => Current.Text;
    public static Color MutedText => Current.MutedText;
    public static Color Hover => Current.Hover;

    public static bool IsWindows95 => currentTheme == "Windows 95";

    public static void SetTheme(string themeName, bool save = true)
    {
        if (!themeNames.Contains(themeName))
            return;

        currentTheme = themeName;

        if (save)
            SaveThemeName();
    }

    public static void Apply(Form form, bool styleButtons = true)
    {
        form.BackColor = Main;
        form.ForeColor = Text;

        form.Font = IsWindows95
            ? new Font("Microsoft Sans Serif", 9)
            : new Font("Segoe UI", 10);

        ApplyToControls(form.Controls, styleButtons);
    }

    private static void ApplyToControls(
        Control.ControlCollection controls,
        bool styleButtons)
    {
        foreach (Control control in controls)
        {
            switch (control)
            {
                case Label label:
                    label.ForeColor = Text;
                    label.BackColor =
                        label.Parent is Panel ? Panel : Main;
                    break;

                case TextBox textBox:
                    textBox.BackColor = Input;
                    textBox.ForeColor = Text;
                    textBox.BorderStyle = IsWindows95
                        ? BorderStyle.Fixed3D
                        : BorderStyle.FixedSingle;
                    break;

                case ComboBox comboBox:
                    comboBox.BackColor = Input;
                    comboBox.ForeColor = Text;
                    break;

                case NumericUpDown numeric:
                    numeric.BackColor = Input;
                    numeric.ForeColor = Text;
                    break;

                case Button button when styleButtons:
                    button.BackColor = Panel;
                    button.ForeColor = Text;

                    if (IsWindows95)
                    {
                        button.FlatStyle = FlatStyle.Standard;
                        button.UseVisualStyleBackColor = false;
                        button.Font = new Font(
                            "Microsoft Sans Serif", 9);
                        button.Cursor = Cursors.Default;
                    }
                    else
                    {
                        button.FlatStyle = FlatStyle.Flat;
                        button.UseVisualStyleBackColor = false;
                        button.Font = new Font(
                            "Segoe UI", 10, FontStyle.Bold);
                        button.Cursor = Cursors.Hand;

                        button.FlatAppearance.BorderColor = Accent;
                        button.FlatAppearance.BorderSize = 1;
                        button.FlatAppearance.MouseOverBackColor = Hover;
                        button.FlatAppearance.MouseDownBackColor = Accent;
                    }
                    break;

                case DataGridView grid:
                    grid.BackgroundColor = Main;
                    grid.GridColor = Accent;
                    grid.BorderStyle = IsWindows95
                        ? BorderStyle.Fixed3D
                        : BorderStyle.FixedSingle;

                    grid.EnableHeadersVisualStyles = false;

                    grid.ColumnHeadersDefaultCellStyle.BackColor = Panel;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;

                    grid.DefaultCellStyle.BackColor = Input;
                    grid.DefaultCellStyle.ForeColor = Text;
                    grid.DefaultCellStyle.SelectionBackColor = Accent;
                    grid.DefaultCellStyle.SelectionForeColor =
                        IsWindows95 ? Color.White : Text;

                    grid.AlternatingRowsDefaultCellStyle.BackColor = Panel;
                    grid.RowHeadersDefaultCellStyle.BackColor = Panel;
                    grid.RowHeadersDefaultCellStyle.ForeColor = Text;
                    break;

                case TableLayoutPanel table:
                    table.BackColor = Main;
                    break;

                case Panel panel:
                    panel.BackColor = Panel;
                    break;

                case GroupBox groupBox:
                    groupBox.BackColor = Panel;
                    groupBox.ForeColor = Text;
                    break;
            }

            if (control.HasChildren)
                ApplyToControls(control.Controls, styleButtons);
        }
    }

    private static string LoadThemeName()
    {
        try
        {
            if (File.Exists(settingsFile))
            {
                string? savedTheme =
                    System.Text.Json.JsonSerializer.Deserialize<string>(
                        File.ReadAllText(settingsFile));

                if (savedTheme != null && themeNames.Contains(savedTheme))
                    return savedTheme;
            }
        }
        catch
        {
            // При ошибке загрузки используется тема по умолчанию.
        }

        return "Windows 95";
    }

    private static void SaveThemeName()
    {
        try
        {
            Directory.CreateDirectory(settingsDirectory);

            File.WriteAllText(
                settingsFile,
                System.Text.Json.JsonSerializer.Serialize(currentTheme));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить тему: {ex.Message}",
                "Настройки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}