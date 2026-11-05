using Model.Services;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IUnitCatalog>().To<UnitCatalog>().InSingletonScope();
            Bind<Logic>().ToSelf().InSingletonScope();
        }
    }
}
