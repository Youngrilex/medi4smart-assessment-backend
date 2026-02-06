using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediSmart.Api.Data;
using MediSmart.Api.Models;



namespace MediSmart.Api.Service
{
    public class RegistrationService : IRegistrationService

    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        // Create
        public Registration Create(Registration registration)

        {
            try
            {
                // Basic validation
                if (string.IsNullOrEmpty(registration.LastName) ||
                    string.IsNullOrEmpty(registration.FirstName) ||
                    string.IsNullOrEmpty(registration.Email) ||
                    string.IsNullOrEmpty(registration.Phone))
                {
                    throw new ArgumentException("Name, Email, and PhoneNumber are required.");
                }
                _context.Registrations.Add(registration);
                _context.SaveChanges();
                return registration;
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new ApplicationException("An error occurred while creating the registration.", ex);
            }
        }

        // Read
        public Registration GetById(int id)
        {
            try
            {
                var record = _context.Registrations.FirstOrDefault(r => r.Id == id);
                if (record == null) throw new ApplicationException("Registration not found.");
                return (record);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new ApplicationException("An error occurred while retrieving the registration.", ex);
            }
        }

        public List<Registration> GetAll()
        {
            try
            {
                var records = _context.Registrations.ToList();
                return (records);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new ApplicationException("An error occurred while retrieving registrations.", ex);
            }
        }

        // Update
        public Registration Update(int id, Registration updated)
        {
            try
            {
                var record = _context.Registrations.FirstOrDefault(r => r.Id == id);
                if (record == null)
                    throw new ApplicationException("Registration not found.");

                record.FirstName = updated.FirstName;
                record.LastName = updated.LastName;
                record.Email = updated.Email;
                record.Phone = updated.Phone;
                record.Address = updated.Address;
                record.City = updated.City;
                record.State = updated.State;
                record.Country = updated.Country;
                record.DateOfBirth = updated.DateOfBirth;
                record.Gender = updated.Gender;

                _context.SaveChanges();
                return (record);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while updating the registration.", ex);
            }
        }

        // Delete
        public bool Delete(int id)
        {
            try
            {
                var record = _context.Registrations.FirstOrDefault(r => r.Id == id);
                if (record == null) throw new ApplicationException("Registration not found.");

                _context.Registrations.Remove(record);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while deleting the registration.", ex);
            }
        }
    }
}