using Minesweeper.Data;

namespace Minesweeper.Forms;

public partial class RegistrationForm : Form
{
    private readonly TextBox usernameBox;
    private readonly TextBox passwordBox;
    private readonly TextBox confirmPasswordBox;

    // Цветовая палитра DarkSlateGray
    private static readonly Color MainColor =
        Color.DarkSlateGray;

    private static readonly Color PanelColor =
        Color.FromArgb(45, 70, 70);

    private static readonly Color InputColor =
        Color.FromArgb(35, 55, 55);

    private static readonly Color AccentColor =
        Color.FromArgb(117, 183, 165);

    private static readonly Color TextColor =
        Color.FromArgb(230, 240, 235);

    private static readonly Color MutedTextColor =
        Color.FromArgb(180, 205, 195);

    public RegistrationForm()
    {
        Text = "Регистрация";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        BackColor = MainColor;
        ForeColor = TextColor;
        Font = new Font("Segoe UI", 10);

        var titleLabel = new Label
        {
            Text = "СОЗДАНИЕ АККАУНТА",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(360, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = AccentColor,
            BackColor = MainColor
        };

        var usernameLabel = new Label
        {
            Text = "Имя пользователя",
            Location = new Point(30, 65),
            AutoSize = true,
            ForeColor = MutedTextColor,
            BackColor = MainColor
        };

        usernameBox = CreateTextBox(
            new Point(30, 89),
            50);

        var passwordLabel = new Label
        {
            Text = "Пароль (не менее 8 символов)",
            Location = new Point(30, 125),
            AutoSize = true,
            ForeColor = MutedTextColor,
            BackColor = MainColor
        };

        passwordBox = CreateTextBox(
            new Point(30, 149));

        passwordBox.UseSystemPasswordChar = true;

        var confirmLabel = new Label
        {
            Text = "Повторите пароль",
            Location = new Point(30, 185),
            AutoSize = true,
            ForeColor = MutedTextColor,
            BackColor = MainColor
        };

        confirmPasswordBox = CreateTextBox(
            new Point(30, 209));

        confirmPasswordBox.UseSystemPasswordChar = true;

        var registerButton = CreateButton(
            "Зарегистрироваться",
            new Point(30, 265),
            new Size(340, 40));

        registerButton.Click += async (sender, e) =>
        {
        registerButton.Enabled = false;

        try
        {
            if (passwordBox.Text != confirmPasswordBox.Text)
            {
                MessageBox.Show(
                    "Пароли не совпадают.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool registered = await AuthService.RegisterAsync(
                usernameBox.Text,
                passwordBox.Text);

            if (!registered)
            {
                MessageBox.Show(
                    "Такое имя пользователя уже занято.",
                    "Регистрация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                "Регистрация прошла успешно! Теперь войдите в аккаунт.",
                "Регистрация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Проверьте данные",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка регистрации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    registerButton.Enabled = true;
            }
        };

        Controls.AddRange(new Control[]
        {
            titleLabel,
            usernameLabel,
            usernameBox,
            passwordLabel,
            passwordBox,
            confirmLabel,
            confirmPasswordBox,
            registerButton
        });

        AcceptButton = registerButton;
    }

    private TextBox CreateTextBox(
        Point location,
        int maxLength = 100)
    {
        return new TextBox
        {
            Location = location,
            Size = new Size(340, 28),
            MaxLength = maxLength,
            BackColor = InputColor,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };
    }

    private Button CreateButton(
        string text,
        Point location,
        Size size)
    {
        var button = new Button
        {
            Text = text,
            Location = location,
            Size = size,
            BackColor = PanelColor,
            ForeColor = TextColor,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderColor = AccentColor;
        button.FlatAppearance.BorderSize = 1;

        button.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(75, 115, 105);

        button.FlatAppearance.MouseDownBackColor =
            AccentColor;

        return button;
    }
}