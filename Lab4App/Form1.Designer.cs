namespace Lab4App;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblGreeting = null!;
    private Button btnUpdate = null!;
    private Button btnOpenForm2 = null!;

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
        btnOpenForm2 = new Button();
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

        btnOpenForm2.Location = new Point(200, 85);
        btnOpenForm2.Name = "btnOpenForm2";
        btnOpenForm2.Size = new Size(160, 34);
        btnOpenForm2.Text = "Открыть форму 2";
        btnOpenForm2.UseVisualStyleBackColor = true;
        btnOpenForm2.Click += BtnOpenForm2_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 180);
        Controls.Add(lblGreeting);
        Controls.Add(btnUpdate);
        Controls.Add(btnOpenForm2);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Форма 1";
        ResumeLayout(false);
        PerformLayout();
    }
}
