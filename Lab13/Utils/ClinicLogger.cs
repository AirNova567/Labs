using System.Text;
using ClinicApp.Events;

namespace ClinicApp.Utils;

public class ClinicLogger
{
    private const string AlertsDir = "alerts";
    private readonly string _logPath;

    public ClinicLogger(string logPath = "clinic.log")
    {
        _logPath = logPath;
    }

    public void LogInfo(string message)
    {
        Write("INFO", message);
    }

    public void LogWarning(string message)
    {
        Write("WARN", message);
    }

    public void LogError(string message)
    {
        Write("ERROR", message);
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e)
    {
        LogInfo($"Новий пацієнт #{e.PatientId}: {e.FullName}");
    }

    public void OnAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        LogInfo($"Запис #{e.AppointmentId} створено: пацієнт #{e.PatientId} → лікар #{e.DoctorId}");
    }

    public void OnUrgentAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        string message = $"ТЕРМІНОВИЙ запис #{e.AppointmentId}";
        if (!string.IsNullOrWhiteSpace(e.Notes))
        {
            message += $": {e.Notes}";
        }

        LogWarning(message);
        WriteAlert(message);
    }

    public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
    {
        string message = $"Запис #{e.AppointmentId} скасовано";
        if (!string.IsNullOrWhiteSpace(e.Notes))
        {
            message += $": {e.Notes}";
        }

        LogInfo(message);
    }

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
    {
        LogInfo($"Запис #{e.AppointmentId} завершено");
    }

    public void OnPaymentReceived(object? sender, PaymentEventArgs e)
    {
        LogInfo($"Оплата запису #{e.AppointmentId}: {e.Amount.ToString("F2")} грн");
    }

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
    {
        LogInfo($"План лікування #{e.PlanId} завершено: пацієнт #{e.PatientId}, {e.Diagnosis}");
    }

    public string[] GetLastLines(int n)
    {
        if (!Exists() || n <= 0)
        {
            return new string[0];
        }

        string[] lines = File.ReadAllLines(_logPath, Encoding.UTF8);
        int skip = Math.Max(0, lines.Length - n);
        string[] result = new string[lines.Length - skip];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = lines[skip + i];
        }

        return result;
    }

    public void Clear()
    {
        if (Exists())
        {
            File.Delete(_logPath);
        }
    }

    public bool Exists()
    {
        return File.Exists(_logPath);
    }

    private void WriteAlert(string message)
    {
        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

        try
        {
            Directory.CreateDirectory(AlertsDir);
            string path = Path.Combine(AlertsDir, $"urgent_{DateTime.Now:yyyy-MM-dd}.txt");
            File.AppendAllText(path, line, Encoding.UTF8);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private void Write(string level, string message)
    {
        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level,-5}] {message}{Environment.NewLine}";

        try
        {
            File.AppendAllText(_logPath, line, Encoding.UTF8);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
