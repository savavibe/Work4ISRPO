namespace Lab4App;

partial class Form2
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblBye = null!;
    private Button btnSayBye = null!;
    private Button btnBack = null!;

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
        lblBye = new Label();
        btnSayBye = new Button();
        btnBack = new Button();
        SuspendLayout();

        lblBye.AutoSize = true;
        lblBye.Font = new Font("Segoe UI", 14F);
        lblBye.Location = new Point(30, 30);
        lblBye.Name = "lblBye";
        lblBye.Text = "Пока!";

        btnSayBye.Location = new Point(30, 85);
        btnSayBye.Name = "btnSayBye";
        btnSayBye.Size = new Size(140, 34);
        btnSayBye.Text = "Попрощаться";
        btnSayBye.UseVisualStyleBackColor = true;
        btnSayBye.Click += BtnSayBye_Click;

        btnBack.Location = new Point(185, 85);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(140, 34);
        btnBack.Text = "Назад";
        btnBack.UseVisualStyleBackColor = true;
        btnBack.Click += BtnBack_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 180);
        Controls.Add(lblBye);
        Controls.Add(btnSayBye);
        Controls.Add(btnBack);
        Name = "Form2";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Форма 2";
        ResumeLayout(false);
        PerformLayout();
    }
}
