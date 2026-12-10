namespace Minesweeper.Forms;

public partial class MainMenuForm : Form
{
    private readonly long userId;

    public MainMenuForm(long userId)
    {
        this.userId = userId;

        Text = "Сапёр — главное меню";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 400);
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

        var rulesButton = new Button
        {
            Text = "Правила",
            Size = new Size(90, 30),
            Location = new Point(
            ClientSize.Width - 100, 10
        ),
            Font = new Font("Segoe UI", 8),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            BackColor = AppTheme.Panel,
            ForeColor = AppTheme.Text,
            UseVisualStyleBackColor = false
        };
        rulesButton.FlatAppearance.BorderSize = 1;
        rulesButton.FlatAppearance.BorderColor = AppTheme.Accent;
        rulesButton.FlatAppearance.MouseOverBackColor = AppTheme.Hover;

        var newGameButton = CreateButton("Новая игра", 140);
        var statisticsButton = CreateButton("Моя статистика", 198);
        var settingsButton = CreateButton("Настройки", 256);
        var exitButton = CreateButton("Выход", 314);

        // Открытие правил игры
        rulesButton.Click += (sender, e) =>
        {
            MessageBox.Show(
                this,
                "ЦЕЛЬ ИГРЫ\n" +
                "Откройте все клетки, под которыми нет мин.\n\n" +

                "КАК ИГРАТЬ\n" +
                "• Левая кнопка мыши — открыть клетку.\n" +
                "• Правая кнопка мыши — поставить или убрать флажок.\n" +
                "• Число показывает количество мин в восьми соседних клетках.\n" +
                "• Если количество флажков вокруг числа совпадает с ним, " +
                "можно открыть остальные соседние клетки.\n" +
                "• Если рядом с клеткой нет мин, безопасная область " +
                "откроется автоматически.\n\n" +

                "ПОБЕДА И ПОРАЖЕНИЕ\n" +
                "Победа — все клетки без мин открыты.\n" +
                "Если открыть мину, игра закончится.\n\n" +

                "Первая открытая клетка всегда безопасна.\n" +
                "Таймер запускается после первого открытия.",

                "Правила игры — Сапёр",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        };

        // Новая игра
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

        // Статистика
        statisticsButton.Click += (sender, e) =>
        {
            using var statisticsForm = new StatisticsForm(userId);
            this.Hide();
            statisticsForm.ShowDialog(this);
            this.Show();
        };

        // Настройки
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

        // Выход
        exitButton.Click += (sender, e) => Close();

        Controls.AddRange(new Control[]
        {
            title,
            subtitle,
            rulesButton,
            newGameButton,
            statisticsButton,
            settingsButton,
            exitButton
        });

        ApplyMenuTheme();
        rulesButton.BringToFront();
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

        if (Controls[0] is Label title)
        {
            title.BackColor = AppTheme.Main;
            title.ForeColor = AppTheme.Accent;
        }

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