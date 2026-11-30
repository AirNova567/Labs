using System.Globalization;
using System.Text;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class CsvImporter
{
    private const int FieldCount = 5;

    public ImportResult ImportPatients(Clinic clinic, string filePath)
    {
        ImportResult result = new ImportResult();

        if (!File.Exists(filePath))
        {
            result.AddError(0, $"Файл не знайдено: {filePath}");
            return result;
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            int lineNumber = i + 1;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (i == 0 && line.StartsWith("FirstName", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                (string firstName, string lastName, DateTime dateOfBirth, BloodType bloodType, string phone) = ParseFields(line);
                Patient patient = new Patient(firstName, lastName, dateOfBirth, bloodType, phone);
                clinic.Patients.Add(patient);
                result.AddSuccess();
            }
            catch (Exception ex)
            {
                result.AddError(lineNumber, ex.Message);
            }
        }

        return result;
    }

    public static (string FirstName, string LastName, DateTime DateOfBirth, BloodType BloodType, string Phone) ParseFields(string line)
    {
        string[] parts = line.Split(',');
        if (parts.Length != FieldCount)
        {
            throw new FormatException($"Рядок має {parts.Length} {FieldWord(parts.Length)} замість {FieldCount}.");
        }

        string dateText = parts[2].Trim();
        if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateOfBirth))
        {
            throw new FormatException($"Некоректна дата народження: \"{dateText}\".");
        }

        string bloodText = parts[3].Trim();
        BloodType bloodType = BloodType.Unknown;
        if (bloodText.Length > 0)
        {
            if (!Enum.TryParse(bloodText, true, out bloodType) || !Enum.IsDefined(typeof(BloodType), bloodType))
            {
                throw new FormatException($"Невідомий тип крові: \"{bloodText}\".");
            }
        }

        return (parts[0].Trim(), parts[1].Trim(), dateOfBirth, bloodType, parts[4].Trim());
    }

    private static string FieldWord(int count)
    {
        int lastTwo = count % 100;
        int last = count % 10;

        if (lastTwo >= 11 && lastTwo <= 14)
        {
            return "полів";
        }

        if (last == 1)
        {
            return "поле";
        }

        if (last >= 2 && last <= 4)
        {
            return "поля";
        }

        return "полів";
    }
}
