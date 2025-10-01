using iPalmsAccess.Shared.EFCoreUtilities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace iPalmsAccess.Shared.Base
{
    public class BaseFilter<Entity> : GeneralPagingFilter
        where Entity : class
    {

        public virtual Expression<Func<Entity, bool>> BuildEntityPredicate()
        {
            return PredicateBuilder.True<Entity>();
        }
        public GeneralPagingFilter GetPagingFilter()
        {
            return this as GeneralPagingFilter;
        }




    }
}
