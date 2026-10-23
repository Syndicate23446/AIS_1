using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using (DataContext context = new DataContext())
            {
                context.Database.Initialize(false);
            }
        }
    }
}
