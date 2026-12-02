using Minesweeper.Data;

namespace Minesweeper.Forms;

public partial class RegistrationForm : Form
{
    private readonly TextBox usernameBox;
    private readonly TextBox passwordBox;
    private readonly TextBox confirmPasswordBox;

    public RegistrationForm()
    {
        Text = "Регистрация";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var titleLabel = new Label
        {
            Text = "СОЗДАНИЕ АККАУНТА",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Location = new Point(20, 15),
            Size = new Size(360, 40),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var usernameLabel = new Label
        {
            Text = "Имя пользователя",
            Location = new Point(30, 65),
            AutoSize = true
        };

        usernameBox = CreateTextBox(new Point(30, 89), 50);

        var passwordLabel = new Label
        {
            Text = "Пароль (не менее 8 символов)",
            Location = new Point(30, 125),
            AutoSize = true
        };

        passwordBox = CreateTextBox(new Point(30, 149));
        passwordBox.UseSystemPasswordChar = true;

        var confirmLabel = new Label
        {
            Text = "Повторите пароль",
            Location = new Point(30, 185),
            AutoSize = true
        };

        confirmPasswordBox = CreateTextBox(new Point(30, 209));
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

        AppTheme.Apply(this);
        titleLabel.ForeColor = AppTheme.Accent;

        usernameLabel.ForeColor = AppTheme.MutedText;
        passwordLabel.ForeColor = AppTheme.MutedText;
        confirmLabel.ForeColor = AppTheme.MutedText;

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
            BackColor = AppTheme.Input,
            ForeColor = AppTheme.Text,
            BorderStyle = AppTheme.IsWindows95
                ? BorderStyle.Fixed3D
                : BorderStyle.FixedSingle,
            Font = AppTheme.IsWindows95
                ? new Font("Microsoft Sans Serif", 9)
                : new Font("Segoe UI", 10)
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
            BackColor = AppTheme.Panel,
            ForeColor = AppTheme.Text
        };

        if (AppTheme.IsWindows95)
        {
            button.FlatStyle = FlatStyle.Standard;
            button.UseVisualStyleBackColor = false;
            button.Font = new Font("Microsoft Sans Serif", 9);
            button.Cursor = Cursors.Default;
        }
        else
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            button.FlatAppearance.BorderColor = AppTheme.Accent;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = AppTheme.Hover;
            button.FlatAppearance.MouseDownBackColor = AppTheme.Accent;
        }

        return button;
    }
}