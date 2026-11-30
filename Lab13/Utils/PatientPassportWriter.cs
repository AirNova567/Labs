using System.Text;
using ClinicApp.Events;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class PatientPassportWriter
{
    private readonly Clinic _clinic;
    private readonly string _folder;

    public PatientPassportWriter(Clinic clinic, string folder = "patients")
    {
        _clinic = clinic;
        _folder = folder;
        Directory.CreateDirectory(_folder);
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e) => WritePassport(e.PatientId);

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e) => WritePassport(e.PatientId);

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e) => WritePassport(e.PatientId);

    private void WritePassport(int patientId)
    {
        Patient? patient = _clinic.Patients.FindById(patientId);
        if (patient == null)
        {
            return;
        }

        try
        {
            string path = Path.Combine(_folder, $"passport_{patientId}.txt");
            using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

            writer.WriteLine($"=== Паспорт пацієнта #{patient.Id} ===");
            writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");

            WritePersonalData(writer, patient);
            WriteMedicalRecords(writer, patientId);
            WriteAppointments(writer, patientId);
            WriteTreatmentPlans(writer, patientId);

            writer.WriteLine();
            writer.WriteLine($"Неоплачений борг: {_clinic.Billing.GetPatientDebt(patientId).ToString("F2")} грн");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося записати паспорт пацієнта #{patientId}: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Не вдалося записати паспорт пацієнта #{patientId}: {ex.Message}");
        }
    }

    private static void WritePersonalData(StreamWriter writer, Patient patient)
    {
        writer.WriteLine();
        writer.WriteLine("--- Особисті дані ---");
        writer.WriteLine($"Ім'я: {patient.FullName}");
        writer.WriteLine($"Дата народження: {patient.DateOfBirth:dd.MM.yyyy}");
        writer.WriteLine($"Вік: {ClinicFormatter.FormatAge(patient.Age)}");
        writer.WriteLine($"Група крові: {ClinicFormatter.FormatBloodType(patient.BloodType)}");
        writer.WriteLine($"Телефон: {ClinicFormatter.FormatPhone(patient.Phone)}");
    }

    private void WriteMedicalRecords(StreamWriter writer, int patientId)
    {
        MedicalRecord[] records = _clinic.MedicalRecords.GetByPatient(patientId);

        writer.WriteLine();
        writer.WriteLine("--- Діагнози ---");
        int count = 0;
        foreach (MedicalRecord record in records)
        {
            if (record is Diagnosis diagnosis)
            {
                writer.WriteLine(diagnosis);
                count++;
            }
        }
        WriteEmptyMark(writer, count);

        writer.WriteLine();
        writer.WriteLine("--- Аналізи ---");
        count = 0;
        foreach (MedicalRecord record in records)
        {
            if (record is LabResult labResult)
            {
                writer.WriteLine(labResult);
                count++;
            }
        }
        WriteEmptyMark(writer, count);

        writer.WriteLine();
        writer.WriteLine("--- Рецепти ---");
        count = 0;
        foreach (MedicalRecord record in records)
        {
            if (record is Prescription prescription)
            {
                writer.WriteLine(prescription);
                count++;
            }
        }
        WriteEmptyMark(writer, count);
    }

    private void WriteAppointments(StreamWriter writer, int patientId)
    {
        Appointment[] appointments = _clinic.Appointments.GetByPatient(patientId);

        writer.WriteLine();
        writer.WriteLine("--- Записи на прийом ---");
        foreach (Appointment appointment in appointments)
        {
            writer.WriteLine(appointment);
        }
        WriteEmptyMark(writer, appointments.Length);
    }

    private void WriteTreatmentPlans(StreamWriter writer, int patientId)
    {
        TreatmentPlan[] plans = _clinic.TreatmentPlans.GetByPatient(patientId);

        writer.WriteLine();
        writer.WriteLine("--- Плани лікування ---");
        foreach (TreatmentPlan plan in plans)
        {
            writer.WriteLine(plan);
        }
        WriteEmptyMark(writer, plans.Length);
    }

    private static void WriteEmptyMark(StreamWriter writer, int count)
    {
        if (count == 0)
        {
            writer.WriteLine("немає");
        }
    }
}
