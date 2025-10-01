using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Base
{
    public class BaseProfile<Entity, EntityViewModel>
    {
        protected readonly Profile _profile;
        public BaseProfile(Profile profile)
        {
            _profile = profile;
            ConfigMapperToViewModel();
            ConfigMapperToEntity();
        }
        protected virtual void ConfigMapperToEntity()
        {
            _profile.CreateMap<EntityViewModel, Entity>();
        }

        protected virtual void ConfigMapperToViewModel()
        {
            _profile.CreateMap<Entity, EntityViewModel>();
        }


    }
}
