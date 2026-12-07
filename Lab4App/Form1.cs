namespace Lab4App;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        lblGreeting.Text = GetGreetingText();
    }

    private static string GetGreetingText()
    {
        return "Привет!";
    }
}
