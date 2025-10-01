using AutoMapper;

namespace iPalmsAccess.MillReceivingService.Mapper
{
    public class ProfileInitializer:Profile
    {
        public ProfileInitializer()
        {
            new MappingProfileGrading(this);
            new MappingProfileGradingItem(this);
        }
    }
}
