using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;

namespace BUS
{

public class ThongBaoBUS
    {
        private ThongBaoDAO dal = new ThongBaoDAO();

        public List<ThongBaoDTO> GetAll()
        {
            return dal.GetAll();
        }

        public void Add(ThongBaoDTO tb)
        {
            dal.Insert(tb);
        }

        public void Update(ThongBaoDTO tb)
        {
            dal.Update(tb);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
