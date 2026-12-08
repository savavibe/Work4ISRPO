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

    private void BtnOpenForm2_Click(object? sender, EventArgs e)
    {
        using var form2 = new Form2();
        form2.ShowDialog(this);
    }

    private static string GetGreetingText()
    {
        return "Приветики! (ветка Addfunction)";
    }
}
