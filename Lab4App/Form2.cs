namespace Lab4App;

public partial class Form2 : Form
{
    public Form2()
    {
        InitializeComponent();
    }

    private void BtnSayBye_Click(object? sender, EventArgs e)
    {
        lblBye.Text = "Пока! До встречи!";
    }

    private void BtnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
