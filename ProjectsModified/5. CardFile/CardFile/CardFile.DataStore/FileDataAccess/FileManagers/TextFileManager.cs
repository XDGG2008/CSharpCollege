using CardFile.DataStore.DataCollection;
using CardFile.DataStore.Dtos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardFile.DataStore.FileDataAccess.FileManagers
{
    public class TextFileManager : IFileManager
    {
        public void OpenFromFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new StreamReader(fs))
                {
                    var records = new List<CardDto>();

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (string.IsNullOrEmpty(line))
                        {
                            continue;
                        }

                        var lineParts = line.Split(';');
                        // 10 полей — старый формат, 13 — новый (с отпуском и штрафами)
                        if (lineParts.Length != 10 && lineParts.Length != 13)
                        {
                            throw new Exception($"В строке файла {fileName} неверное количество полей");
                        }

                        var newCard = new CardDto();

                        if (int.TryParse(lineParts[0], out var id))
                        {
                            newCard.Id = id;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение Id");
                        }

                        newCard.FirstName = lineParts[1];
                        newCard.MiddleName = lineParts[2];
                        newCard.LastName = lineParts[3];

                        if (DateTime.TryParse(lineParts[4], out var birthDate))
                        {
                            newCard.BirthDate = birthDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение BirthDate");
                        }

                        newCard.Department = lineParts[5];
                        newCard.Position = lineParts[6];

                        if (DateTime.TryParse(lineParts[7], out var employmentDate))
                        {
                            newCard.EmploymentDate = employmentDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение EmploymentDate");
                        }

                        if (lineParts[8] == "-")
                        {
                            newCard.DismissalDate = null;
                        }
                        else if (DateTime.TryParse(lineParts[8], out var dismissalDate))
                        {
                            newCard.DismissalDate = dismissalDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение DismissalDate");
                        }

                        if (decimal.TryParse(lineParts[9], out var salary))
                        {
                            newCard.Salary = salary;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение Salary");
                        }

                        // Новые поля (отпуск и штрафы) — если формат расширенный
                        if (lineParts.Length >= 13)
                        {
                            if (lineParts[10] == "-" || string.IsNullOrEmpty(lineParts[10]))
                            {
                                newCard.VacationStart = null;
                            }
                            else if (DateTime.TryParse(lineParts[10], out var vacationStart))
                            {
                                newCard.VacationStart = vacationStart;
                            }
                            else
                            {
                                throw new Exception($"В строке файла {fileName} неверное значение VacationStart");
                            }

                            if (lineParts[11] == "-" || string.IsNullOrEmpty(lineParts[11]))
                            {
                                newCard.VacationEnd = null;
                            }
                            else if (DateTime.TryParse(lineParts[11], out var vacationEnd))
                            {
                                newCard.VacationEnd = vacationEnd;
                            }
                            else
                            {
                                throw new Exception($"В строке файла {fileName} неверное значение VacationEnd");
                            }

                            if (decimal.TryParse(lineParts[12], out var fines))
                            {
                                newCard.Fines = fines;
                            }
                            else
                            {
                                throw new Exception($"В строке файла {fileName} неверное значение Fines");
                            }
                        }

                        records.Add(newCard);
                    }

                    collection.ReplaceAll(records);
                }
            }
        }

        public void SaveToFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                using (var writer = new StreamWriter(fs))
                {
                    foreach (var item in collection.GetAll())
                    {
                        writer.WriteLine($"{item.Id};{item.FirstName};{item.MiddleName};{item.LastName};" +
                            $"{item.BirthDate.ToShortDateString()};{item.Department};{item.Position};" +
                            $"{item.EmploymentDate.ToShortDateString()};{item.DismissalDate?.ToShortDateString() ?? "-"};" +
                            $"{item.Salary};{item.VacationStart?.ToShortDateString() ?? "-"};" +
                            $"{item.VacationEnd?.ToShortDateString() ?? "-"};{item.Fines}");
                    }
                }
            }
        }
    }
}
