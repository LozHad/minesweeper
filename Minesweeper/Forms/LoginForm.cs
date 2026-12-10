using Minesweeper.Data;

namespace Minesweeper.Forms;

public partial class LoginForm : Form
{
    private readonly TextBox usernameBox;
    private readonly TextBox passwordBox;

    public long LoggedInUserId { get; private set; }

    public LoginForm()
    {
        Text = "Вход в Сапёр";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(400, 280);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var titleLabel = new Label
        {
            Text = "САПЁР",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(360, 45),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var usernameLabel = new Label
        {
            Text = "Имя пользователя",
            Location = new Point(30, 72),
            AutoSize = true
        };

        usernameBox = new TextBox
        {
            Location = new Point(30, 96),
            Size = new Size(340, 28),
            MaxLength = 50
        };

        var passwordLabel = new Label
        {
            Text = "Пароль",
            Location = new Point(30, 137),
            AutoSize = true
        };

        passwordBox = new TextBox
        {
            Location = new Point(30, 161),
            Size = new Size(340, 28),
            UseSystemPasswordChar = true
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
            this.Hide();
            form.ShowDialog(this);
            this.Show();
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

        // Применяем выбранную тему ко всему окну.
        AppTheme.Apply(this);

        // Заголовок выделяем акцентным цветом.
        titleLabel.ForeColor = AppTheme.Accent;

        // Подписи делаем менее яркими.
        usernameLabel.ForeColor = AppTheme.MutedText;
        passwordLabel.ForeColor = AppTheme.MutedText;

        AcceptButton = loginButton;
    }

    private Button CreateButton(
        string text,
        Point location,
        Size size)
    {
        return new Button
        {
            Text = text,
            Location = location,
            Size = size
        };
    }
}