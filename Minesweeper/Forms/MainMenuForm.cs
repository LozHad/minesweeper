namespace Minesweeper.Forms;

public partial class MainMenuForm : Form
{
    private readonly long userId;

    public MainMenuForm(long userId)
    {
        this.userId = userId;

        Text = "Сапёр — главное меню";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 440);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label
        {
            Text = "САПЁР",
            Font = new Font("Segoe UI", 26, FontStyle.Bold),
            Location = new Point(30, 25),
            Size = new Size(360, 55),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var subtitle = new Label
        {
            Text = "Найди все мины и не взорвись!",
            Font = new Font("Segoe UI", 10),
            Location = new Point(30, 80),
            Size = new Size(360, 30),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var newGameButton = CreateButton("Новая игра", 125);
        var statisticsButton = CreateButton("Моя статистика", 190);
        var settingsButton = CreateButton("Настройки", 255);
        var exitButton = CreateButton("Выход", 320);

        newGameButton.Click += (sender, e) =>
        {
            using var difficultyForm = new DifficultyForm();

            if (difficultyForm.ShowDialog(this) != DialogResult.OK)
                return;

            this.Hide();

            using var gameForm = new GameForm(
                userId,
                difficultyForm.SelectedDifficulty,
                difficultyForm.SelectedWidth,
                difficultyForm.SelectedHeight,
                difficultyForm.SelectedMines);

            gameForm.ShowDialog(this);
            this.Show();
        };

        statisticsButton.Click += (sender, e) =>
        {
            using var statisticsForm = new StatisticsForm(userId);
            this.Hide();
            statisticsForm.ShowDialog(this);
            this.Show();
        };

        settingsButton.Click += (sender, e) =>
        {
            using var settingsForm = new SettingsForm();
            this.Hide();
            if (settingsForm.ShowDialog(this) == DialogResult.OK)
            {
                ApplyMenuTheme();
            }
            this.Show();
        };

        exitButton.Click += (sender, e) => Close();

        Controls.AddRange(new Control[]
        {
            title,
            subtitle,
            newGameButton,
            statisticsButton,
            settingsButton,
            exitButton
        });

        ApplyMenuTheme();
    }

    private void ApplyMenuTheme()
    {
        AppTheme.Apply(this);

        foreach (Control control in Controls)
        {
            if (control is Label label)
            {
                label.BackColor = AppTheme.Main;
                label.ForeColor = AppTheme.MutedText;
            }
        }

        // Заголовок меню выделяем акцентным цветом.
        if (Controls[0] is Label title)
        {
            title.BackColor = AppTheme.Main;
            title.ForeColor = AppTheme.Accent;
        }

        // Повторно оформляем кнопки после смены темы.
        foreach (Control control in Controls)
        {
            if (control is Button button)
            {
                ApplyButtonTheme(button);
            }
        }

        BackColor = AppTheme.Main;
    }

    private static Button CreateButton(string text, int top)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(80, top),
            Size = new Size(260, 48)
        };

        ApplyButtonTheme(button);

        return button;
    }

    private static void ApplyButtonTheme(Button button)
    {
        button.BackColor = AppTheme.Panel;
        button.ForeColor = AppTheme.Text;

        if (AppTheme.IsWindows95)
        {
            button.FlatStyle = FlatStyle.Standard;
            button.UseVisualStyleBackColor = false;
            button.Font = new Font(
                "Microsoft Sans Serif", 10);

            button.Cursor = Cursors.Default;
        }
        else
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;

            button.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            button.Cursor = Cursors.Hand;

            button.FlatAppearance.BorderColor = AppTheme.Accent;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = AppTheme.Hover;
            button.FlatAppearance.MouseDownBackColor = AppTheme.Accent;
        }
    }
}