using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalApp.DataAccess;
using HospitalApp.Entities;

namespace HospitalApp.Business
{
    public class PatientService
    {
        private PatientRepository _patientRepo = new PatientRepository();

        public List<Patient> GetAll()
        {
            return _patientRepo.GetAll();
        }

        public List<Patient> Search(string keyword)
        {
            return _patientRepo.Search(keyword);
        }

        private bool IsValidFinFormat(string fin)
        {
            if (fin.Length != 7) return false;

            foreach (char ch in fin)
            {
                bool isLetter = (ch >= 'A' && ch <= 'Z');
                bool isDigit = (ch >= '0' && ch <= '9');
                if (!isLetter && !isDigit)
                    return false;
            }
            return true;
        }

        private void ValidatePatient(Patient p)
        {
            p.FinCode = p.FinCode == null ? "" : p.FinCode.Trim().ToUpperInvariant();
            p.FullName = p.FullName == null ? "" : p.FullName.Trim();
            p.Phone = p.Phone == null ? "" : p.Phone.Trim();

            if (!IsValidFinFormat(p.FinCode))
                throw new Exception("FİN kod yalnız latın hərf və rəqəmlərdən ibarət 7 simvol olmalıdır!");

            if (string.IsNullOrWhiteSpace(p.FullName))
                throw new Exception("Pasiyentin adını və soyadını daxil edin!");

            if (string.IsNullOrWhiteSpace(p.Phone))
                throw new Exception("Telefon nömrəsini daxil edin!");

            if (p.BirthDate.Date > DateTime.Today)
                throw new Exception("Doğum tarixi gələcək tarix ola bilməz!");

            if (p.Gender != "Kişi" && p.Gender != "Qadın")
                throw new Exception("Cins seçilməlidir!");

            if (_patientRepo.FinCodeExists(p.FinCode, p.PatientId))
                throw new Exception("Bu FİN kod ilə qeydiyyatda olan pasiyent artıq mövcuddur!");
        }

        public void Add(Patient p)
        {
            p.PatientId = 0;
            ValidatePatient(p);

            try
            {
                _patientRepo.Add(p);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Bu FİN kod artıq qeydiyyatdadır!");
                throw;
            }
        }

        public void Update(Patient p)
        {
            if (p.PatientId <= 0)
                throw new Exception("Yeniləmək üçün cədvəldən pasiyent seçin!");

            ValidatePatient(p);

            try
            {
                _patientRepo.Update(p);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Bu FİN kod başqa pasiyentə aiddir!");
                throw;
            }
        }

        public void Delete(int patientId)
        {
            if (patientId <= 0)
                throw new Exception("Silmək üçün cədvəldən pasiyent seçin!");

            try
            {
                _patientRepo.Delete(patientId);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    throw new Exception("Bu pasiyentin qəbul tarixçəsi olduğu üçün silinə bilməz!");
                throw;
            }
        }
    }
}