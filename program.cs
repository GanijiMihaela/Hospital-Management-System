using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Patient> patients = new List<Patient>();
        SeedData(patients);

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=============================================");
            Console.WriteLine("   HOSPITAL PATIENT MANAGEMENT SYSTEM v2.1   ");
            Console.WriteLine("=============================================");
            Console.ResetColor();
            Console.WriteLine("1. Add New Patient");
            Console.WriteLine("2. List All Patients (Quick View)");
            Console.WriteLine("3. Search & Manage Specific Patient (Full Card)");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();
            if (choice == "1") AddPatient(patients);
            else if (choice == "2") ShowPatients(patients);
            else if (choice == "3") SearchAndManage(patients);
            else if (choice == "0") break;
        }
    }

    static void SeedData(List<Patient> patients)
    {
        var p1 = new Patient { Name = "Ivan Georgiev", Age = 45, Room = 101, Bed = 1, Temperature = 38.2 };
        p1.Allergies.Add("Analgin");
        p1.Treatments.Add("Vitamin C");
        p1.AssignedLabs.Add("Blood Test");
        p1.LabResults.Add("CRP: 45 (High)");
        patients.Add(p1);
    }

    static void AddPatient(List<Patient> patients)
    {
        try
        {
            Console.Write("Name: "); string name = Console.ReadLine();
            Console.Write("Age: "); int age = int.Parse(Console.ReadLine());
            Console.Write("Temperature: "); double temp = double.Parse(Console.ReadLine());
            Console.Write("Room: "); int room = int.Parse(Console.ReadLine());
            Console.Write("Bed: "); int bed = int.Parse(Console.ReadLine());
            patients.Add(new Patient { Name = name, Age = age, Temperature = temp, Room = room, Bed = bed });
        }
        catch { Console.WriteLine("Invalid input!"); }
        Console.ReadKey();
    }

    static void ShowPatients(List<Patient> patients)
    {
        Console.Clear();
        foreach (var p in patients) PrintPatientHeader(p);
        Console.WriteLine("\nPress any key...");
        Console.ReadKey();
    }

    static void SearchAndManage(List<Patient> patients)
    {
        Console.Write("Search Patient by Name: ");
        string name = Console.ReadLine();
        var patient = patients.FirstOrDefault(p => p.Name.ToLower().Contains(name.ToLower()));
        if (patient != null) ManagePatientMenu(patient);
        else { Console.WriteLine("Not found!"); Console.ReadKey(); }
    }

    static void ManagePatientMenu(Patient p)
    {
        bool stayInMenu = true;
        while (stayInMenu)
        {
            Console.Clear();
            PrintPatientHeader(p); // ТУК ВЕЧЕ ЩЕ ВИЖДАШ ВСИЧКО
            Console.WriteLine("\n--- OPTIONS ---");
            Console.WriteLine("1. Add Therapy | 2. Remove Therapy | 3. Assign Lab | 4. Add Result | 5. Add Allergy | 0. Back");

            string action = Console.ReadLine();
            switch (action)
            {
                case "1":
                    Console.Write("Medications (comma separated): ");
                    var meds = Console.ReadLine().Split(',').Select(x => x.Trim());
                    foreach (var m in meds) p.AddTreatment(m);
                    break;
                case "2":
                    Console.Write("Remove which therapy?: ");
                    p.Treatments.Remove(Console.ReadLine());
                    break;
                case "3":
                    Console.Write("Assign Test: ");
                    p.AssignedLabs.Add(Console.ReadLine());
                    break;
                case "4":
                    Console.Write("Lab Result: ");
                    p.LabResults.Add(Console.ReadLine());
                    break;
                case "5":
                    Console.Write("Allergy: ");
                    p.Allergies.Add(Console.ReadLine());
                    break;
                case "0": stayInMenu = false; break;
            }
            if (stayInMenu) { Console.WriteLine("\nDone! Press any key..."); Console.ReadKey(); }
        }
    }

    static void PrintPatientHeader(Patient p)
    {
        if (p.Allergies.Any() || p.Temperature >= 37.5) Console.ForegroundColor = ConsoleColor.Red;
        else Console.ForegroundColor = ConsoleColor.Blue;

        Console.WriteLine("\n================ HOSPITAL CARD ================");
        Console.WriteLine($"PATIENT: {p.Name.ToUpper()} | TEMP: {p.Temperature}°C | ROOM: {p.Room} (Bed {p.Bed})");
        Console.ResetColor();

        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine("ALLERGIES: " + (p.Allergies.Any() ? string.Join(", ", p.Allergies) : "NONE"));

        Console.WriteLine("\nACTIVE THERAPY:");
        if (p.Treatments.Any()) p.Treatments.ForEach(t => Console.WriteLine($"- {t}"));
        else Console.WriteLine("- No therapy assigned.");

        Console.WriteLine("\nASSIGNED LABS:");
        if (p.AssignedLabs.Any()) p.AssignedLabs.ForEach(l => Console.WriteLine($"- {l}"));
        else Console.WriteLine("- No labs pending.");

        Console.WriteLine("\nLAB RESULTS:");
        if (p.LabResults.Any()) p.LabResults.ForEach(r => Console.WriteLine($"- {r}"));
        else Console.WriteLine("- No results available.");
        Console.WriteLine("===============================================");
    }
}

class Patient
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Temperature { get; set; }
    public int Room { get; set; }
    public int Bed { get; set; }
    public List<string> Allergies { get; set; } = new List<string>();
    public List<string> Treatments { get; set; } = new List<string>();
    public List<string> AssignedLabs { get; set; } = new List<string>();
    public List<string> LabResults { get; set; } = new List<string>();

    public void AddTreatment(string medName)
    {
        if (string.IsNullOrWhiteSpace(medName)) return;
        if (Allergies.Any(a => a.Equals(medName, StringComparison.OrdinalIgnoreCase)))
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"!!! ALERT: ALLERGY TO {medName} (ANAPHYLAXIS RISK) !!!");
            Console.ResetColor();
            Console.Write("Add anyway? (y/n): ");
            if (Console.ReadLine().ToLower() == "y") Treatments.Add(medName + " (RISK)");
        }
        else { Treatments.Add(medName); }
    }
}
