namespace Lab4App;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblGreeting = null!;
    private Button btnUpdate = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblGreeting = new Label();
        btnUpdate = new Button();
        SuspendLayout();

        lblGreeting.AutoSize = true;
        lblGreeting.Font = new Font("Segoe UI", 14F);
        lblGreeting.Location = new Point(30, 30);
        lblGreeting.Name = "lblGreeting";
        lblGreeting.Text = "Привет!";

        btnUpdate.Location = new Point(30, 85);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(150, 34);
        btnUpdate.Text = "Обновить текст";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += BtnUpdate_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 180);
        Controls.Add(lblGreeting);
        Controls.Add(btnUpdate);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Форма 1";
        ResumeLayout(false);
        PerformLayout();
    }
}
