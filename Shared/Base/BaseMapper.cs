using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Base
{

    public class BaseMapper<Entity, ViewModel>
        where Entity : class
        where ViewModel : class

    {

        protected IMapper _mapper;

        public BaseMapper(IMapper mapper)
        {
            if (mapper != null)
                _mapper = mapper;

        }

        public virtual Entity ToEntity(ViewModel viewModel)
        {
            if (_mapper != null)
                return _mapper.Map<Entity>(viewModel);
            return null;
        }

        public virtual ViewModel ToViewModel(Entity entity)
        {
            if (_mapper != null)
                return _mapper.Map<ViewModel>(entity);
            return null;
        }

        public virtual IEnumerable<Entity> ToEntityList(IEnumerable<ViewModel> viewModels)
        {
            if (_mapper != null)
                return _mapper.Map<IEnumerable<Entity>>(source: viewModels);
            return new List<Entity>();
        }

        public virtual IEnumerable<ViewModel> ToViewModelList(IEnumerable<Entity> entities)
        {
            if (_mapper != null)
                return _mapper.Map<IEnumerable<ViewModel>>(source: entities);
            return new List<ViewModel>();
        }

    }
}
