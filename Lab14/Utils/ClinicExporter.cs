using System.Text;
using ClinicApp.Interfaces;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class ClinicExporter
{
    private readonly Clinic _clinic;
    private readonly string _baseDir;

    public ClinicExporter(Clinic clinic, string baseDir = "reports")
    {
        _clinic = clinic;
        _baseDir = baseDir;
    }

    public string ExportPatients()
    {
        Patient[] patients = _clinic.Patients.GetAll();
        string path = BuildPath("patients.txt");

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);
        WriteHeader(writer, "Пацієнти");
        for (int i = 0; i < patients.Length; i++)
        {
            Patient p = patients[i];
            writer.WriteLine($"{i + 1,3}. [{p.Id}] {p.FullName} | {ClinicFormatter.FormatAge(p.Age)} | {ClinicFormatter.FormatBloodType(p.BloodType)} | {ClinicFormatter.FormatPhone(p.Phone)}");
        }
        WriteFooter(writer, "Всього", patients.Length);

        return path;
    }

    public string ExportAppointments()
    {
        Appointment[] appointments = _clinic.Appointments.GetAll();
        string path = BuildPath("appointments.txt");

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);
        WriteHeader(writer, "Записи на прийом");
        for (int i = 0; i < appointments.Length; i++)
        {
            writer.WriteLine($"{i + 1,3}. {appointments[i]}");
        }
        WriteFooter(writer, "Всього", appointments.Length);

        return path;
    }

    public string ExportBilling()
    {
        IPayable[] unpaid = _clinic.Billing.GetAllUnpaid();
        string path = BuildPath("billing.txt");

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);
        WriteHeader(writer, "Неоплачені записи");
        for (int i = 0; i < unpaid.Length; i++)
        {
            writer.WriteLine($"{i + 1,3}. {unpaid[i]}");
        }
        WriteFooter(writer, "Всього неоплачених", unpaid.Length);
        writer.WriteLine($"Загальний борг: {_clinic.Billing.GetTotalDebt().ToString("F2")} грн");

        return path;
    }

    public string ExportTreatmentPlans()
    {
        TreatmentPlan[] plans = _clinic.TreatmentPlans.GetAll();
        string path = BuildPath("treatment_plans.txt");

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);
        WriteHeader(writer, "Плани лікування");
        for (int i = 0; i < plans.Length; i++)
        {
            writer.WriteLine($"{i + 1,3}. {plans[i]}");
        }
        WriteFooter(writer, "Всього", plans.Length);

        return path;
    }

    public string[] ExportAll()
    {
        return new string[]
        {
            ExportPatients(),
            ExportAppointments(),
            ExportBilling(),
            ExportTreatmentPlans()
        };
    }

    private string BuildPath(string fileName)
    {
        string directory = Path.Combine(_baseDir, DateTime.Now.ToString("yyyy-MM-dd"));
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, fileName);
    }

    private static void WriteHeader(StreamWriter writer, string title)
    {
        writer.WriteLine($"=== {title} — звіт ===");
        writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");
        writer.WriteLine(new string('-', 40));
    }

    private static void WriteFooter(StreamWriter writer, string label, int count)
    {
        writer.WriteLine(new string('-', 40));
        writer.WriteLine($"{label}: {count}");
    }
}
