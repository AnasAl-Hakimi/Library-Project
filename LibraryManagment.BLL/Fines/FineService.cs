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
        public static int? CreateFine(FineDTO fine)
        {
            if (fine == null) return null;

            return DAL.FineRepository.Add(fine);

        }

        public static bool UpdateFine(FineDTO fine)
        {
            if (fine == null) return false;

            return DAL.FineRepository.Update(fine);

        }

        public static bool DeleteFine(int fineID)
        {
            if (fineID < 1) return false;

            return DAL.FineRepository.Delete(fineID);
        }

        public static FineDTO GetFineByID(int fineID)
        {
            if (fineID < 1) return null;

            return DAL.FineRepository.GetByID(fineID);

        }

        public static DataTable GetAllFines()
        {
            return DAL.FineRepository.GetAll();
        }
    }
}
