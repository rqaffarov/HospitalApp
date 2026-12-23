using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalApp.DataAccess;
using HospitalApp.Entities;

namespace HospitalApp.Business
{
    public class DoctorService
    {
        private DoctorRepository _doctorRepo = new DoctorRepository();

        public List<Doctor> GetAll()
        {
            return _doctorRepo.GetAll();
        }

        public Doctor GetById(int doctorId)
        {
            return _doctorRepo.GetById(doctorId);
        }

        private void ValidateDoctor(Doctor d)
        {
            if (string.IsNullOrWhiteSpace(d.FullName))
                throw new Exception("Həkimin adını və soyadını daxil edin!");

            if (d.Fee <= 0)
                throw new Exception("Qəbul haqqı 0-dan böyük olmalıdır!");

            if (d.Experience < 0)
                throw new Exception("Təcrübə mənfi ola bilməz!");

            if (d.DepartmentId <= 0)
                throw new Exception("Şöbə seçilməlidir!");
        }

        public void Add(Doctor d)
        {
            d.FullName = d.FullName == null ? "" : d.FullName.Trim();
            ValidateDoctor(d);
            _doctorRepo.Add(d);
        }

        public void Update(Doctor d)
        {
            if (d.DoctorId <= 0)
                throw new Exception("Yeniləmək üçün cədvəldən həkim seçin!");

            d.FullName = d.FullName == null ? "" : d.FullName.Trim();
            ValidateDoctor(d);
            _doctorRepo.Update(d);
        }

        public void Delete(int doctorId)
        {
            if (doctorId <= 0)
                throw new Exception("Silmək üçün cədvəldən həkim seçin!");

            try
            {
                _doctorRepo.Delete(doctorId);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    throw new Exception("Bu həkimə bağlı qəbul qeydləri olduğu üçün silinə bilməz!");
                throw;
            }
        }
    }
}