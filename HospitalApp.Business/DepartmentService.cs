using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalApp.DataAccess;
using HospitalApp.Entities;

namespace HospitalApp.Business
{
    public class DepartmentService
    {
        private DepartmentRepository _depRepo = new DepartmentRepository();

        public List<Department> GetAll()
        {
            return _depRepo.GetAll();
        }

        public void Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Şöbə adı boş ola bilməz!");

            try
            {
                Department dep = new Department();
                dep.Name = name.Trim();
                _depRepo.Add(dep);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Bu adda şöbə artıq mövcuddur!");
                throw;
            }
        }
    }
}