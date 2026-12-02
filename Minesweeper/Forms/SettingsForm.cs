namespace Minesweeper.Forms;

public class SettingsForm : Form
{
    private readonly string originalTheme = AppTheme.CurrentTheme;

    private readonly ComboBox themeBox;
    private readonly Panel previewPanel;
    private readonly Label previewTitle;
    private readonly Label previewText;
    private readonly Button previewButton;

    public SettingsForm()
    {
        Text = "Настройки оформления";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(430, 390);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = "ОФОРМЛЕНИЕ",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            Location = new Point(20, 20),
            Size = new Size(390, 40),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var description = new Label
        {
            Text = "Выбери цветовую тему приложения:",
            Location = new Point(30, 80),
            Size = new Size(370, 25)
        };

        themeBox = new ComboBox
        {
            Location = new Point(30, 110),
            Size = new Size(370, 32),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        themeBox.Items.AddRange(AppTheme.ThemeNames);
        themeBox.SelectedItem = AppTheme.CurrentTheme;

        previewPanel = new Panel
        {
            Location = new Point(30, 165),
            Size = new Size(370, 125)
        };

        previewTitle = new Label
        {
            Text = "Предварительный просмотр",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Location = new Point(15, 15),
            Size = new Size(340, 30)
        };

        previewText = new Label
        {
            Text = "Так будет выглядеть интерфейс игры",
            Location = new Point(15, 50),
            Size = new Size(340, 25)
        };

        previewButton = new Button
        {
            Text = "Пример кнопки",
            Location = new Point(15, 82),
            Size = new Size(170, 32)
        };

        previewPanel.Controls.AddRange(new Control[]
        {
            previewTitle,
            previewText,
            previewButton
        });

        var saveButton = new Button
        {
            Text = "Сохранить",
            Location = new Point(30, 320),
            Size = new Size(175, 42)
        };

        var cancelButton = new Button
        {
            Text = "Отмена",
            Location = new Point(225, 320),
            Size = new Size(175, 42)
        };

        themeBox.SelectedIndexChanged += (sender, e) =>
        {
            if (themeBox.SelectedItem is string selectedTheme)
            {
                AppTheme.SetTheme(selectedTheme, save: false);
                UpdatePreview();
            }
        };

        saveButton.Click += (sender, e) =>
        {
            if (themeBox.SelectedItem is string selectedTheme)
            {
                AppTheme.SetTheme(selectedTheme);
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        cancelButton.Click += (sender, e) =>
        {
            AppTheme.SetTheme(originalTheme, save: false);

            DialogResult = DialogResult.Cancel;
            Close();
        };

        // Если пользователь закрыл окно крестиком,
        // возвращаем первоначальную тему.
        FormClosing += (sender, e) =>
        {
            if (DialogResult != DialogResult.OK)
            {
                AppTheme.SetTheme(originalTheme, save: false);
            }
        };

        Controls.AddRange(new Control[]
        {
            title,
            description,
            themeBox,
            previewPanel,
            saveButton,
            cancelButton
        });

        UpdatePreview();
    }

    private void UpdatePreview()
    {
        AppTheme.Apply(this);
        previewPanel.BackColor = AppTheme.Panel;

        previewTitle.BackColor = AppTheme.Panel;
        previewTitle.ForeColor = AppTheme.Accent;

        previewText.BackColor = AppTheme.Panel;
        previewText.ForeColor = AppTheme.MutedText;

        previewButton.BackColor = AppTheme.Panel;
        previewButton.ForeColor = AppTheme.Text;

        // Не переопределяем FlatStyle:
        // AppTheme сам выбирает стиль для Windows 95
        // и остальных тем.
    }
}