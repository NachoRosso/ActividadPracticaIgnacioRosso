using RepositoryTP1.Domain;

using System.Data;

namespace RepositoryTP1.Data
{
    public class ArticuloRepositoryADO : IArticuloRepository
    {
        public List<Articulo> GetAllArticulos()
        {
            List<Articulo> articulos = new List<Articulo>();
            DataTable dt = DataHelper.GetInstance().ExecuteSPQuery("SP_GET_All_Articulos");
            foreach (DataRow dr in dt.Rows)
            {
                Articulo articulo = new Articulo();
                articulo.ID = Convert.ToInt32(dr["ID"]);
                articulo.Nombre = dr["Nombre"].ToString()!;
                articulo.PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]);

                articulos.Add(articulo);
            }

            return articulos;
        }

        public Articulo GetArticulo(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(Articulo articulo)
        {
            throw new NotImplementedException();
        }
    }
}
