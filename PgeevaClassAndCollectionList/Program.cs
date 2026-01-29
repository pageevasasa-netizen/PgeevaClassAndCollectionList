using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PgeevaClassAndCollectionList
{ 

// Описание класса футбольных команд
class FootballTeam
{
    public string Name { get; set; }              
    public string Coach { get; set; }             
    public int Points { get; set; }             
    public int Position { get; set; }
}

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнила студентка группы 23ИС Пагеева Александра");
            // Создаем коллекцию футбольных команд
            List<FootballTeam> teams = new List<FootballTeam>();

            // Создаем и сохраняем в ней следующие объекты
            teams.Add(new FootballTeam()
            {
                Name = "Метеор",
                Coach = "Иванов",
                Points = 12,
                Position = 10
            });

            teams.Add(new FootballTeam()
            {
                Name = "Вымпел",
                Coach = "Петров",
                Points = 16,
                Position = 7
            });

            teams.Add(new FootballTeam()
            {
                Name = "Комета",
                Coach = "Сидоров",
                Points = 25,
                Position = 1
            });

            teams.Add(new FootballTeam()
            {
                Name = "Арсенал",
                Coach = "Григорьев",
                Points = 22,
                Position = 4
            });

            teams.Add(new FootballTeam()
            {
                Name = "Буровик",
                Coach = "Дорогин",
                Points = 18,
                Position = 6
            });

            // Выводим на экран свойства всех объектов коллекции
            Show(teams, "Начальное содержание");

            // Добавляем перед объектом с Названием = "Комета" новый объект
            FootballTeam newTeam = new FootballTeam()
            {
                Name = "Звезда",
                Coach = "Тетерин",
                Points = 14,
                Position = 9
            };

            // Находим индекс команды "Комета" и вставляем перед ней
            int indexToInsert = teams.FindIndex(t => t.Name == "Комета");
            if (indexToInsert != -1)
            {
                teams.Insert(indexToInsert, newTeam);
            }
            else
            {
                teams.Add(newTeam); // если не нашли, добавляем в конец
            }

            Show(teams, "Вставлена команда Звезда");

            // Удаляем из коллекции объект с ID = 2
            if (teams.Count > 1)
            {
                FootballTeam teamToRemove = teams[1];
                teams.Remove(teamToRemove);
                Show(teams, "Удалена команда с ID = 2");
            }

            // Находим в коллекции все команды с количеством очков >= 18
            List<FootballTeam> winners = teams.FindAll(x => x.Points >= 18);
            Show(winners, "Команды с очками >= 18 (Winners)");

            // Упорядочиваем все объекты коллекции по свойствам Название и Текущее место
            teams.Sort(CompareByNameAndPosition);
            Show(teams, "Сортировка по названию и текущему месту");

            Console.ReadKey();
        }

        // Метод – показывает свойства объектов коллекции (точно как в примере)
        static void Show(List<FootballTeam> col, string comment)
        {
            Console.Write("//////////////");
            Console.Write(" " + comment + " ");
            Console.WriteLine("//////////////");

            // цикл по объектам коллекции
            foreach (FootballTeam t in col)
            {
                Console.Write($"Индекс = {col.IndexOf(t)}; ");
                Console.WriteLine($"Команда: название {t.Name}, тренер {t.Coach}, очки {t.Points}, место {t.Position}");
            }
        }

        // Метод сравнения объектов класса FootballTeam по названию и текущему месту
        static int CompareByNameAndPosition(FootballTeam t1, FootballTeam t2)
        {
            // Сначала сравниваем по названию
            int nameCompare = t1.Name.CompareTo(t2.Name);

            if (nameCompare == 0)
            {
                // Если названия одинаковые, сравниваем по месту
                if (t1.Position < t2.Position) return -1;
                if (t1.Position == t2.Position) return 0;
                else return 1;
            }

            return nameCompare;
        }
    }
}