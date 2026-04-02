using System;

class Program
{
public struct Tasks
    {
        public string Title;
        public string DeadLine;
        public string Priority;
        public bool Status;

        public Tasks(string title, string deadLine, string priority, bool status)
        {
            Title = title;
            DeadLine = deadLine;
            Priority = priority;
            Status = status;
        }
        public void Show()
        {
            Console.WriteLine($"{Title} - {DeadLine} - {Priority} - {Status}");
        }

    }
    public static void AddTasks(Tasks[] tasks, ref int count)
    {
        string title, deadline;
        string priority = "";
        int check;
        bool status = false;
        Console.WriteLine("Введите название:");
        title = Console.ReadLine();
        Console.WriteLine("Введите дедлайн (дд.мм.гг):");
        deadline = Console.ReadLine();
        Console.WriteLine("Введите приоритет (1 - низкий. 2 - средний. 3 - высокий.):");
        check = int.Parse(Console.ReadLine());
        switch (check)
        {
            case 1:
                priority = "Low";
                break;
            case 2:
                priority = "Medium";
                break;
            case 3:
                priority = "High";
                break;
            default:
                Console.WriteLine("Неправильный ввод");
                break;
        }
        if (count < tasks.Length)
        {
            tasks[count] = new Tasks(title, deadline, priority, status);
            count++;
        }
        else
            Console.WriteLine("Нет свободного места для задачи");

    }
    public static void ShowTasks(Tasks[] tasks, int count)
    {
        for (int i = 0; i < count; i++)
        {
            tasks[i].Show();

        }
    }
    public static void CompleteTask(Tasks[] tasks, int count)
    {
        int x;
        Console.WriteLine($"Выбери какую задачу ты хочешь отметить выполненным от 1 до {count}: ");
        ShowTasks(tasks, count);
        x = int.Parse(Console.ReadLine());
        if (x > 0 && x <= count)
            tasks[x - 1].Status = true;
        else
            Console.WriteLine("Вы ввели неправильный номер");

    }
    public static void DeleteTask(Tasks[] tasks, ref int count)
    {
        int x;
        Console.WriteLine($"Выбери какую задачу ты хочешь удалить от 1 до {count}: ");
        ShowTasks(tasks, count);
        x = int.Parse(Console.ReadLine());
        if (x > 0 && x <= count)
        {
            for (int i = x - 1; i < count - 1; i++)
            {
                tasks[i] = tasks[i + 1];

            }
            count--;
        }

        else
            Console.WriteLine("Вы ввели неправильный номер");

    }

    static void Main()
    {
        int a, x;
        int count = 0;
        Console.WriteLine("Сколько максимум задач планируешь хранить?");
        a = int.Parse(Console.ReadLine());
        Tasks[] tasks = new Tasks[a];
        while (true)
        {
            Console.WriteLine("1.Показать задачи\n2.Добавить задачу\n3.Удалить задачу\n4.Отметить выполненным\n5.Выход");
            x = int.Parse(Console.ReadLine());
            switch (x)
            {
                case 1:
                    ShowTasks(tasks, count);
                    break;
                case 2:
                    AddTasks(tasks, ref count);
                    break;
                case 3:
                    DeleteTask(tasks, ref count);
                    break;
                case 4:
                    CompleteTask(tasks, count);
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Введен неправильный пункт");
                    break;
            }
        }

    }
}
