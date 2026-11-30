using System.Text;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class SessionManager
{
    private readonly string _sessionPath;

    public SessionManager(string sessionPath = "session.dat")
    {
        _sessionPath = sessionPath;
    }

    public bool Exists()
    {
        return File.Exists(_sessionPath);
    }

    public void Save(Clinic clinic)
    {
        using StreamWriter writer = new StreamWriter(_sessionPath, false, Encoding.UTF8);

        writer.WriteLine("[PATIENTS]");
        foreach (Patient p in clinic.Patients.GetAll())
        {
            writer.WriteLine($"{p.FirstName},{p.LastName},{p.DateOfBirth:dd.MM.yyyy},{p.BloodType},{p.Phone}");
        }
        writer.WriteLine("[END]");
    }

    public int Load(Clinic clinic)
    {
        if (!Exists())
        {
            return 0;
        }

        int added = 0;
        string section = "";

        foreach (string rawLine in File.ReadAllLines(_sessionPath, Encoding.UTF8))
        {
            string line = rawLine.Trim();

            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("["))
            {
                section = line;
                continue;
            }

            if (section != "[PATIENTS]")
            {
                continue;
            }

            try
            {
                (string firstName, string lastName, DateTime dateOfBirth, BloodType bloodType, string phone) = CsvImporter.ParseFields(line);

                if (PatientExists(clinic, firstName, lastName, dateOfBirth))
                {
                    continue;
                }

                clinic.Patients.Add(new Patient(firstName, lastName, dateOfBirth, bloodType, phone));
                added++;
            }
            catch (Exception)
            {
            }
        }

        return added;
    }

    private static bool PatientExists(Clinic clinic, string firstName, string lastName, DateTime dateOfBirth)
    {
        foreach (Patient p in clinic.Patients.GetAll())
        {
            if (p.FirstName == firstName && p.LastName == lastName && p.DateOfBirth.Date == dateOfBirth.Date)
            {
                return true;
            }
        }

        return false;
    }
}
