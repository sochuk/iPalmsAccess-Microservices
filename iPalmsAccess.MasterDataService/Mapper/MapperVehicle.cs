using AutoMapper;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.MasterDataService.Models;
using iPalmsAccess.Shared.Base;

namespace iPalmsAccess.masterdataService.Mapper
{
    public class MapperVMVehicle : BaseMapper<MVEHICLE, VMVehicle>
    {
        private readonly PMSContextEstate _context;
        public MapperVMVehicle(IMapper mapper, PMSContextEstate context) : base(mapper)
        {
            _context = context;
        }

        public override IEnumerable<VMVehicle> ToViewModelList(IEnumerable<MVEHICLE> entities)
        {
            var viewModels = base.ToViewModelList(entities);
            (from a in viewModels
             join b in _context.MVEHICLETYPE on a.TYPEID equals b.ID
             select new { a, b }
            ).ToList().ForEach(d => {
                d.a.TYPENAME = d.b.NAME;
                d.a.HMKM = d.b.HMKM;
            });
            return viewModels;
        }
    }


    public class MappingProfileVMVehicle : BaseProfile<MVEHICLE, VMVehicle>
    {
        public MappingProfileVMVehicle(Profile profile) : base(profile)
        {
        }
    }
}
