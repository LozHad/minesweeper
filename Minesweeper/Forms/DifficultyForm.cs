namespace Minesweeper.Forms;

public partial class DifficultyForm : Form
{
    private readonly ComboBox difficultyBox;
    private readonly NumericUpDown widthBox;
    private readonly NumericUpDown heightBox;
    private readonly NumericUpDown minesBox;

    public string SelectedDifficulty =>
        difficultyBox.SelectedItem?.ToString() ?? "Лёгкий";

    public int SelectedWidth => (int)widthBox.Value;
    public int SelectedHeight => (int)heightBox.Value;
    public int SelectedMines => (int)minesBox.Value;

    public DifficultyForm()
    {
        Text = "Выбор сложности";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var titleLabel = new Label
        {
            Text = "НАСТРОЙКА ИГРЫ",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Location = new Point(25, 10),
            Size = new Size(320, 35),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var difficultyLabel = new Label
        {
            Text = "Уровень сложности:",
            Location = new Point(25, 55),
            AutoSize = true
        };

        difficultyBox = new ComboBox
        {
            Location = new Point(25, 80),
            Size = new Size(320, 30),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        difficultyBox.Items.AddRange(new object[]
        {
            "Лёгкий",
            "Средний",
            "Сложный",
            "Кастомный"
        });

        difficultyBox.SelectedIndex = 0;

        var widthLabel = CreateLabel("Ширина поля:", 125);
        widthBox = CreateNumberBox(210, 123, 5, 30, 9);

        var heightLabel = CreateLabel("Высота поля:", 165);
        heightBox = CreateNumberBox(210, 163, 5, 24, 9);

        var minesLabel = CreateLabel("Количество мин:", 205);
        minesBox = CreateNumberBox(210, 203, 1, 600, 10);

        difficultyBox.SelectedIndexChanged += (sender, e) =>
        {
            ApplyPreset();
        };

        widthBox.ValueChanged += (sender, e) => UpdateMineLimit();
        heightBox.ValueChanged += (sender, e) => UpdateMineLimit();

        var startButton = new Button
        {
            Text = "Начать игру",
            Location = new Point(25, 250),
            Size = new Size(320, 40)
        };

        startButton.Click += (sender, e) =>
        {
            if (minesBox.Value >= widthBox.Value * heightBox.Value)
            {
                MessageBox.Show(
                    "Количество мин должно быть меньше количества клеток.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        var cancelButton = new Button
        {
            Text = "Отмена",
            Location = new Point(25, 295),
            Size = new Size(320, 35)
        };

        cancelButton.Click += (sender, e) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.AddRange(new Control[]
        {
            titleLabel,
            difficultyLabel,
            difficultyBox,
            widthLabel,
            widthBox,
            heightLabel,
            heightBox,
            minesLabel,
            minesBox,
            startButton,
            cancelButton
        });

        // Применяем выбранную тему.
        AppTheme.Apply(this);

        // Заголовок выделяем акцентным цветом.
        titleLabel.BackColor = AppTheme.Main;
        titleLabel.ForeColor = AppTheme.Accent;

        // Подписи делаем контрастными.
        difficultyLabel.ForeColor = AppTheme.Text;
        widthLabel.ForeColor = AppTheme.Text;
        heightLabel.ForeColor = AppTheme.Text;
        minesLabel.ForeColor = AppTheme.Text;
        // Применяем пресет сложности.
        ApplyPreset();
    }

    private static Label CreateLabel(string text, int top)
    {
        return new Label
        {
            Text = text,
            Location = new Point(25, top),
            Size = new Size(175, 25),
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private static NumericUpDown CreateNumberBox(
        int left, int top, int minimum, int maximum, int value)
    {
        return new NumericUpDown
        {
            Location = new Point(left, top),
            Size = new Size(135, 25),
            Minimum = minimum,
            Maximum = maximum,
            Value = value
        };
    }

    private void ApplyPreset()
    {
        switch (SelectedDifficulty)
        {
            case "Лёгкий":
                SetValues(9, 9, 10);
                break;

            case "Средний":
                SetValues(16, 16, 40);
                break;

            case "Сложный":
                SetValues(30, 16, 99);
                break;

            case "Кастомный":
                break;
        }

        bool isCustom = SelectedDifficulty == "Кастомный";

        widthBox.Enabled = isCustom;
        heightBox.Enabled = isCustom;
        minesBox.Enabled = isCustom;
    }

    private void SetValues(int width, int height, int mines)
    {
        widthBox.Value = width;
        heightBox.Value = height;

        UpdateMineLimit();

        minesBox.Value = mines;
    }

    private void UpdateMineLimit()
    {
        decimal maxMines = widthBox.Value * heightBox.Value - 1;

        minesBox.Maximum = Math.Max(1, (int)maxMines);

        if (minesBox.Value > minesBox.Maximum)
            minesBox.Value = minesBox.Maximum;
    }
}