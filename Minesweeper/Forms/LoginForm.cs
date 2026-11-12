using Minesweeper.Data;

namespace Minesweeper.Forms;

public partial class LoginForm : Form
{
    private readonly TextBox usernameBox;
    private readonly TextBox passwordBox;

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

    public long LoggedInUserId { get; private set; }

    public LoginForm()
    {
        Text = "Вход в Сапёр";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(400, 280);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        BackColor = MainColor;
        ForeColor = TextColor;
        Font = new Font("Segoe UI", 10);

        var titleLabel = new Label
        {
            Text = "САПЁР",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(360, 45),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = AccentColor,
            BackColor = MainColor
        };

        var usernameLabel = new Label
        {
            Text = "Имя пользователя",
            Location = new Point(30, 72),
            AutoSize = true,
            ForeColor = MutedTextColor,
            BackColor = MainColor
        };

        usernameBox = new TextBox
        {
            Location = new Point(30, 96),
            Size = new Size(340, 28),
            MaxLength = 50,
            BackColor = InputColor,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };

        var passwordLabel = new Label
        {
            Text = "Пароль",
            Location = new Point(30, 137),
            AutoSize = true,
            ForeColor = MutedTextColor,
            BackColor = MainColor
        };

        passwordBox = new TextBox
        {
            Location = new Point(30, 161),
            Size = new Size(340, 28),
            UseSystemPasswordChar = true,
            BackColor = InputColor,
            ForeColor = TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };

        var loginButton = CreateButton(
            "Войти",
            new Point(30, 215),
            new Size(160, 38));

        var registerButton = CreateButton(
            "Регистрация",
            new Point(210, 215),
            new Size(160, 38));

        loginButton.Click += async (sender, e) =>
        {
        loginButton.Enabled = false;
        registerButton.Enabled = false;

        try
        {
            long? userId = await AuthService.LoginAsync(
                usernameBox.Text,
                passwordBox.Text);

            if (userId == null)
            {
                MessageBox.Show(
                    "Неверное имя пользователя или пароль.",
                    "Ошибка входа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            LoggedInUserId = userId.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Ошибка входа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
                {
                    loginButton.Enabled = true;
                    registerButton.Enabled = true;
                }
            }
        };

        registerButton.Click += (sender, e) =>
        {
            using var form = new RegistrationForm();
            form.ShowDialog(this);
        };

        Controls.AddRange(new Control[]
        {
            titleLabel,
            usernameLabel,
            usernameBox,
            passwordLabel,
            passwordBox,
            loginButton,
            registerButton
        });

        AcceptButton = loginButton;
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
        button.FlatAppearance.MouseDownBackColor = AccentColor;

        return button;
    }
}