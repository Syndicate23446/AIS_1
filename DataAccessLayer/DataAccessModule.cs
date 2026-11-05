using Model;
using Ninject.Modules;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DataAccessModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IUnitOfWorkCreate<Entity, GameState>>()
                .To<EntityUnitOfWorkCreate<Entity, GameState>>()
                .InSingletonScope();
        }
    }
}
