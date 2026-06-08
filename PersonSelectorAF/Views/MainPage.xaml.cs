using PersonSelectorAF.Models;
using PersonSelectorAF.Services;
using PersonSelectorAF.Models;

namespace PersonSelectorAF.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
            LoadClassNamesIntoPicker();
        var testClass = new SchoolClass
        {
            Name = "1A",
            Students = new List<Student>
            {
                //new Student { Name = "Jan" },
                //new Student { Name = "Anna" },
                //new Student { Name = "Olek" }
            }
        };
            fileService.SaveClass(testClass);
        }

    private void LoadClassNamesIntoPicker()
    {
        var picker = ClassPicker;
        if (picker == null) return;
        picker.Items.Clear();
        var names = fileService.GetClassNames();
        foreach (var n in names)
        {
            picker.Items.Add(n);
        }
    }



    public FileService fileService = new FileService();
    public RandomService randomService = new RandomService();
    public SchoolClass currentClass;

    public void OnLoadClassClicked(object sender, EventArgs e)
    {

        ClassEditorLayout.IsVisible = true;

        var picker = ClassPicker;
        if (picker == null)
        {
            ResultLabel.Text = "Brak kontrolki wyboru klasy.";
            return;
        }
        if (picker.SelectedIndex < 0)
        {
            ResultLabel.Text = "Wybierz klasê z listy.";
            return;
        }
        string className = picker.Items[picker.SelectedIndex];
        currentClass = fileService.LoadClass(className);
        ClassNameLabel.Text = "Wczytana Klasa: " + className;
        refreshStudentList();

    }

    public void OnCreateClassClicked(object sender, EventArgs e)
    {
        string newName = NewClassEntry.Text;
        if (string.IsNullOrWhiteSpace(newName))
        {
            ResultLabel.Text = "Podaj nazwê nowej klasy.";
            return;
        }

        var existing = fileService.GetClassNames();
        foreach (var element in existing)
        {
            if (string.Equals(element, newName))
            {
                ResultLabel.Text = "Klasa o takiej nazwie ju¿ istnieje.";
                return;
            }
        }

        

        var newClass = new SchoolClass { Name = newName };
        fileService.SaveClass(newClass);

        LoadClassNamesIntoPicker();
        var picker = ClassPicker;
        if (picker != null)
        {
            int id = picker.Items.IndexOf(newName);
            if (id >= 0) picker.SelectedIndex = id;
        }

        currentClass = fileService.LoadClass(newName);
        ClassEditorLayout.IsVisible = true;
        ClassNameLabel.Text = "Wczytana Klasa: " + newName;
        refreshStudentList();
        NewClassEntry.Text = "";
        ResultLabel.Text = $"Utworzono klasê: {newName}";
    }
    public async void OnDrawPersonClicked(object sender, EventArgs e)
    {
        if (currentClass == null)
        {
            ResultLabel.Text = "Najpierw za³aduj klasê.";
            return;
        }
        //var student = randomService.SelectRandomStudent(currentClass.Students); 
        //if(student != null)
        //{
        //    ResultLabel.Text = $"Wylosowany uczeñ: {student.Name}";
        //}
        //else
        //{
        //    ResultLabel.Text = "Wszyscy uczniowie zostali ju¿ wylosowani.";
        //}
        var avaliable = currentClass.Students.Where(s => s.IsPresent && s.Cooldown == 0).ToList();
        if (avaliable.Count == 0)
        {
            ResultLabel.Text = "Wszyscy uczniowie zostali ju¿ wylosowani.";
            return;
        }
        for (int i = 0; i < 10; i++)
        {
            var temp = avaliable[new Random().Next(avaliable.Count)];
            ResultLabel.Text = $"{temp.Name}";
            await Task.Delay(80);
        }
        var final = avaliable[new Random().Next(avaliable.Count)];
        foreach (var student in currentClass.Students)
        {
            if(student.Cooldown > 0)
            {
                student.Cooldown--;
                if (student.Cooldown == 0)
                {
                    student.WasCalled = false;
                }
                
            }
        }
        final.WasCalled = true;
        final.Cooldown = 3;
        
        fileService.SaveClass(currentClass);
        ResultLabel.Text = $"Wylosowany uczeñ: {final.Name}";
        refreshStudentList();
    }
    private void TestLoad()
    {
        var loaded = fileService.LoadClass("1A");

        ClassList.Text =
        $"Klasa: {loaded.Name}, uczniów: {loaded.Students.Count}";
        currentClass = loaded;
    }
    public void OnAddStudentClicked(object sender, EventArgs e)
    {
        if (currentClass == null)
        {
            ResultLabel.Text = "Najpierw za³aduj klasê.";
            return;
        }
        string studentName = StudentNameEntry.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(studentName))
        {
            ResultLabel.Text = "Podaj imiê ucznia.";
            return;
        }
        bool exists = currentClass.Students.Any(s => s.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase));
        if (exists)
        {
            ResultLabel.Text = "Uczeñ o takim imieniu ju¿ istnieje.";
            return;
        }
        currentClass.Students.Add(new Student { Name = studentName, IsPresent = true, WasCalled = false });
        fileService.SaveClass(currentClass);
        StudentNameEntry.Text = "";
        ResultLabel.Text = $"Dodano ucznia: {studentName}";
        refreshStudentList();
    }
    private void refreshStudentList()
    {
        StudentListLayout.Children.Clear();
        if (currentClass == null)
        {
            return;
        }
        if (currentClass.Students.Count == 0)
        {
            StudentListLayout.Children.Add(new Label { Text = "Brak uczniów w tej klasie" });
        }
        foreach (var student in currentClass.Students)
        {
            Border border = new Border
            {
                Padding = 10,
                Margin = new Thickness(0, 0, 0, 5),
                Stroke = Colors.Gray,
                StrokeThickness = 1,
            };
            VerticalStackLayout container = new VerticalStackLayout
            {
                Spacing = 8
            };

            Label nameLabel = new Label { Text = student.Name, FontSize = 18 };
            HorizontalStackLayout statusRow = new HorizontalStackLayout { Spacing = 15 };
            CheckBox presentCheckbox = new CheckBox { IsChecked = student.IsPresent, BindingContext = student };
            presentCheckbox.CheckedChanged += onPresentChange;
            Label presentLabel = new Label { Text = "Obecny", VerticalOptions = LayoutOptions.Center };
            CheckBox calledCheckBox = new CheckBox { IsChecked = student.WasCalled, BindingContext = student };
            calledCheckBox.CheckedChanged += OnWasCalledChanged;

            Label calledLabel = new Label { Text = "By³ Pytany", VerticalOptions = LayoutOptions.Center };
            statusRow.Children.Add(presentCheckbox);
            statusRow.Children.Add(presentLabel);
            statusRow.Children.Add(calledCheckBox);

            Button deleteButton = new Button { Text = "Usuñ", BackgroundColor = Colors.Red, TextColor = Colors.White, BindingContext = student };
            deleteButton.Clicked += OnDeleteStudentClicked;
            container.Children.Add(nameLabel);
            container.Children.Add(statusRow);
            container.Children.Add(deleteButton);
            border.Content = container;

            StudentListLayout.Children.Add(border);


        }

    }

    private void PresentCheckbox_CheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void onPresentChange(object? sender, CheckedChangedEventArgs e)
    {
        if (currentClass == null)
        {
            return;
        }
        CheckBox? checkbox = sender as CheckBox;
        Student? student = checkbox?.BindingContext as Student;
        if (student == null)
        {
            return;
        }
        student.IsPresent = e.Value;
        fileService.SaveClass(currentClass);
        refreshStudentList();
    }
    private async void OnDeleteStudentClicked(object? sender, EventArgs e)
    {
        if (currentClass == null)
        {
            return;
        }
        Button? deleteButton = sender as Button;
        Student? student = deleteButton?.BindingContext as Student;
        if (student == null)
        {
            return;
        }
        bool confirm = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz usun¹æ ucznia {student.Name}?", "Tak", "Nie");
        if (!confirm)
        {
            return;
        }
        currentClass.Students.Remove(student);

        fileService.SaveClass(currentClass);
        refreshStudentList();
        ResultLabel.Text = $"Usuniêto ucznia: {student.Name}";

    }
    private void OnWasCalledChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (currentClass == null)
        {
            return;
        }
        CheckBox? checkbox = sender as CheckBox;
        Student? student = checkbox?.BindingContext as Student;
        if (student == null)
        {
            return;
        }
        student.WasCalled = e.Value;
        fileService.SaveClass(currentClass);
        refreshStudentList();

    }
}