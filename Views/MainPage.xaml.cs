using RandomStudentPicker.Models;
using RandomStudentPicker.Services;

namespace RandomStudentPicker.Views;

public partial class MainPage : ContentPage
{
    StudentClass currentClass = new StudentClass();
    FileService fileService = new FileService();
    Random random = new Random();

    public MainPage()
    {
        InitializeComponent();
    }

    void AddStudent(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(studentEntry.Text))
        {
            currentClass.Students.Add(studentEntry.Text);
            studentsList.ItemsSource = null;
            studentsList.ItemsSource = currentClass.Students;

            studentEntry.Text = "";
        }
    }

    void DrawStudent(object sender, EventArgs e)
    {
        if (currentClass.Students.Count > 0)
        {
            int index = random.Next(currentClass.Students.Count);
            resultLabel.Text = currentClass.Students[index];
        }
    }

    void SaveClass(object sender, EventArgs e)
    {
        currentClass.ClassName = classEntry.Text;
        fileService.SaveClass(currentClass);
    }

    void LoadClass(object sender, EventArgs e)
    {
        currentClass = fileService.LoadClass(classEntry.Text);

        studentsList.ItemsSource = null;
        studentsList.ItemsSource = currentClass.Students;
    }
}