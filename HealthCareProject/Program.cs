using HealthCareProject.Data;
using HealthCareProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCareProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new HealthCareDbContextFactory().CreateDbContext(args);

            #region Create & Seed Database
            //// Ensure database is created
            //context.Database.EnsureDeleted();
            //context.Database.EnsureCreated();

            //// 1. Add Multiple Doctors
            var doctors = new List<Doctor>
            {
                new Doctor("Dr. Youssef", "Psychiatry"),
                new Doctor("Dr. Magdy", "Cardiology"),
                new Doctor("Dr. Hoda", "Pediatrics"),
                new Doctor("Dr. Tarek", "Dermatology")
            };
            context.Doctors.AddRange(doctors);
            context.SaveChanges();

            //// 2. Add Multiple Patients
            var patients = new List<Patient>
            {
                new Patient("Mahmoud Samir", new DateTime(1985, 8, 22)),
                new Patient("Ahmed Mohsen", new DateTime(1992, 11, 5)),
                new Patient("Karim Mostafa", new DateTime(2005, 1, 30)),
                new Patient("Noha Nabil", new DateTime(1990, 7, 14))
            };
            context.Patients.AddRange(patients);
            context.SaveChanges();

            //// 3. Add Multiple Appointments
            var appointments = new List<Appointment>
            {
                new Appointment(patients[0], doctors[1], DateTime.Now.AddDays(2)),
                new Appointment(patients[1], doctors[2], DateTime.Now.AddDays(3)),
                new Appointment(patients[2], doctors[0], DateTime.Now.AddDays(5)),
                new Appointment(patients[3], doctors[3], DateTime.Now.AddDays(1)),
                new Appointment(patients[0], doctors[0], DateTime.Now.AddDays(7)),
                new Appointment(patients[1], doctors[1], DateTime.Now.AddDays(10))
            };
            context.Appointments.AddRange(appointments);
            context.SaveChanges();
            #endregion

            #region Update
            // Update 1: Change specific doctor's specialization using Change Tracker
            var pediatricsDoctor = context.Doctors.FirstOrDefault(d => d.Specialization == "Pediatrics");
            if (pediatricsDoctor != null)
            {
                pediatricsDoctor.Specialization = "Neonatology (Updated)";
                // EF Core Change Tracker will automatically detect this change!
            }
            context.SaveChanges();
            Console.WriteLine("Updated Pediatrics doctor specialization.");

            // Update 2: Add "VIP - " to the name of patients born before 1990
            var vipPatients = context.Patients
                .Where(p => p.DateOfBirth.Year < 1990)
                .ToList();

            foreach (var p in vipPatients)
            {
                if (!p.Name.StartsWith("VIP"))
                {
                    p.Name = "VIP - " + p.Name;
                }
            }
            // No need for context.Patients.UpdateRange(vipPatients); 
            // SaveChanges() will track and update them automatically.
            context.SaveChanges();
            Console.WriteLine("Updated older patients to VIP status.");

            // Update 3: Postpone all appointments for Dr. Magdy by 1 day
            var magdyAppointments = context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.Doctor.Name == "Dr. Magdy")
                .ToList();

            foreach (var app in magdyAppointments)
            {
                app.AppointmentDate = app.AppointmentDate.AddDays(1);
            }
            context.SaveChanges();
            Console.WriteLine("Rescheduled Dr. Magdy's appointments.");
            #endregion

            #region Read & Query
            //// Read 1: Get Patients and their upcoming appointments using Anonymous Types
            var upcomingVisits = context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate >= DateTime.Now)
                .Select(a => new
                {
                    PatientName = a.Patient.Name,
                    DoctorName = a.Doctor.Name,
                    Date = a.AppointmentDate.ToString("yyyy-MM-dd")
                })
                .ToList();

            Console.WriteLine("\nUpcoming Appointments Schedule:");
            foreach (var visit in upcomingVisits)
            {
                Console.WriteLine($"- {visit.PatientName} has a visit with {visit.DoctorName} on {visit.Date}");
            }

            //// Read 2: Count how many appointments each doctor has
            var doctorsWorkload = context.Appointments
                .Include(a => a.Doctor)
                .GroupBy(a => a.Doctor.Name)
                .Select(g => new { Doctor = g.Key, Count = g.Count() })
                .ToList();

            Console.WriteLine("\nDoctors Workload (Appointments Count):");
            doctorsWorkload.ForEach(d => Console.WriteLine($"{d.Doctor}: {d.Count} appointments"));
            #endregion

            #region Delete
            //// Delete 1: Remove all appointments for "Ahmed Mohsen"
            var ahmedAppointments = context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.Patient.Name.Contains("Ahmed"))
                .ToList();

            if (ahmedAppointments.Any())
            {
                context.Appointments.RemoveRange(ahmedAppointments);
                context.SaveChanges();
                Console.WriteLine("\nDeleted Ahmed's appointments.");
            }

            //// Delete 2: Delete a specific doctor and cascade delete their appointments
            var doctorToLeave = context.Doctors.FirstOrDefault(d => d.Name == "Dr. Tarek");
            if (doctorToLeave != null)
            {
                context.Doctors.Remove(doctorToLeave);
                context.SaveChanges();
                Console.WriteLine("Deleted Dr. Tarek and his related appointments.");
            }

            //// Show remaining active appointments
            var activeAppointments = context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ToList();

            Console.WriteLine("\nRemaining Active Appointments after deletion:");
            foreach (var a in activeAppointments)
            {
                Console.WriteLine($"{a.Patient.Name} with {a.Doctor.Name} on {a.AppointmentDate}");
            }
            #endregion
        }
    }
}
