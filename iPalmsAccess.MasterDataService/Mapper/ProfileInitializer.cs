using AutoMapper;
using iPalmsAccess.masterdataService.Mapper;

namespace iPalmsAccess.MasterDataService.Mapper
{
    public class ProfileInitializer:Profile
    {
        public ProfileInitializer()
        {
            new MappingProfileVMVehicle(this);
        }
    }
}
