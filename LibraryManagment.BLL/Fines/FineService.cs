using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.BLL
{
    public class FineService
    {
        public static int? Create(FineDTO fine)
        {
            if (fine == null) return null;

            return DAL.FineRepository.CreateFine(fine);

        }

        public static bool Update(FineDTO fine)
        {
            if (fine == null) return false;

            return DAL.FineRepository.UpdateFine(fine);

        }

        public static bool Delete(int fineID)
        {
            if (fineID < 1) return false;

            return DAL.FineRepository.DeleteFine(fineID);
        }

        public static FineDTO Get(int fineID)
        {
            if (fineID < 1) return null;

            return DAL.FineRepository.GetFineByID(fineID);

        }

        public static DataTable GetAll()
        {
            return DAL.FineRepository.GetAllFines();
        }
    }
}
