using AutoMapper;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.Models;
using iPalmsAccess.MillReceivingService.Models;
using iPalmsAccess.Shared.Base;
namespace iPalmsAccess.MillReceivingService.Mapper
{
    public class MapperGrading : BaseMapper<TGRADING, VMGrading>
    {
        private readonly PMSContextEstate _context;
        private readonly FileStorageContext _fileStorageContext;
        public MapperGrading(IMapper mapper,PMSContextEstate context,FileStorageContext fileStorageContext) : base(mapper)
        {
            _context = context;
            _fileStorageContext = fileStorageContext;

        }

        public override VMGrading ToViewModel(TGRADING entity)
        {
            var viewModel = base.ToViewModel(entity);
            var spb = _context.TSPB.FirstOrDefault(d => d.SPBNO.Equals(entity.SPBNO) && d.STATUS == "A");
            if (spb != null)
            {
                viewModel.SPBDATE = spb.SPBDATE;
                viewModel.KRANIID = spb.KRANIID;
                viewModel.TRANSPORTIRCODE = spb.TRANSPORTIRCODE;
                viewModel.VEHICLENO = spb.VEHICLENO;
                viewModel.VEHICLENOPOL = spb.VEHICLENOPOL;
                viewModel.DRIVERID = spb.DRIVERID;
                viewModel.DRIVERNAME = spb.DRIVERNAME;
                viewModel.OPERATORID = spb.OPERATORID;
                viewModel.OPERATORNAME = spb.OPERATORNAME;
            }

            var divisi = _context.VDIVISI.FirstOrDefault(d=>d.DIVID.Equals(entity.DIVID));
            if (divisi != null)
            {
                viewModel.UNITID = divisi.UNITCODE;
                viewModel.UNITNAME = divisi.UNITNAME;
                viewModel.DIVID = divisi.DIVID;
                viewModel.DIVNAME = divisi.FULLNAME;
            }

            var mill = _context.VUNIT.FirstOrDefault(d => d.UNITCODE.Equals(entity.MILLID));
            if (mill != null)
            {
                viewModel.MILLNAME = mill.NAME;
            }

            //Grading Items
            (
                from a in viewModel.TGRADINGITEMS
                join b in _context.MGRADINGQUALITY on a.QLYCATID equals b.ID into ab
                from masterGrading in ab.DefaultIfEmpty()
                select new { a, masterGrading }
            ).ToList().ForEach(d => {
                d.a.NAME = d.masterGrading?.NAME??string.Empty;
                d.a.MAXQTY = d.masterGrading?.MAXQTY??0;
                d.a.PROD = d.masterGrading?.PROD ?? string.Empty;
                d.a.MAXQTY = d.masterGrading?.MAXQTY??0;
                d.a.UOM = d.masterGrading?.UOM ?? string.Empty;
                d.a.GROUPID = d.masterGrading?.GROUPID ?? string.Empty;
                d.a.ORDER = d.masterGrading?.ORDER??0;
            });

            //Grading Items Image
            (
                from a in viewModel.TGRADINGITEMS
                join b in _fileStorageContext.TGRADINGIMAGE on a.QLYCATID equals b.QLYCATID into ab
                from image in ab.DefaultIfEmpty()
                select new { a, image }
            ).ToList().ForEach(d => {
                d.a.IMGLATITUDE = d.image?.LATITUDE;
                d.a.IMGLONGITUDE = d.image?.LONGITUDE;
                d.a.IMGUPLOADED = d.image?.UPLOADED;
                d.a.BASE64 = d.image?.BASE64 ?? string.Empty;
            });
            return viewModel;
        }

        public override IEnumerable<VMGrading> ToViewModelList(IEnumerable<TGRADING> entities)
        {    var list = base.ToViewModelList(entities);
            (
                from a in list
                join b in _context.VDIVISI on a.DIVID equals b.DIVID into ab
                from divisi in ab.DefaultIfEmpty()
                join c in _context.VUNIT on a.MILLID equals c.UNITCODE into ac
                from mill in ac.DefaultIfEmpty()
                join d in _context.TSPB on a.SPBNO equals d.SPBNO into ad
                from spb in ad.DefaultIfEmpty()

                select new { viewModel=a, divisi=divisi, mill=mill,spb=spb }               
            ).ToList().ForEach(d => {
                d.viewModel.UNITID = d.divisi?.UNITCODE ?? string.Empty;
                d.viewModel.UNITNAME = d.divisi?.UNITNAME ?? string.Empty; 
                d.viewModel.DIVID = d.divisi?.DIVID ?? string.Empty; 
                d.viewModel.DIVNAME = d.divisi?.FULLNAME ?? string.Empty;
                d.viewModel.MILLNAME = d.mill?.NAME ?? string.Empty;

                d.viewModel.SPBDATE = d.spb?.SPBDATE;
                d.viewModel.KRANIID = d.spb?.KRANIID ?? string.Empty;
                d.viewModel.TRANSPORTIRCODE = d.spb?.TRANSPORTIRCODE ?? string.Empty;
                d.viewModel.VEHICLENO = d.spb?.VEHICLENO ?? string.Empty;
                d.viewModel.VEHICLENOPOL = d.spb?.VEHICLENOPOL ?? string.Empty;
                d.viewModel.DRIVERID = d.spb?.DRIVERID ?? string.Empty;
                d.viewModel.DRIVERNAME = d.spb?.DRIVERNAME ?? string.Empty;
                d.viewModel.OPERATORID = d.spb?.OPERATORID ?? string.Empty;
                d.viewModel.OPERATORNAME = d.spb?.OPERATORNAME ?? string.Empty;
            });
            return list; 
        }
    }

    public class MapperGradingItem : BaseMapper<TGRADINGITEM, VMGradingItem>
    {
        public MapperGradingItem(IMapper mapper) : base(mapper)
        {
              
        }

        

    }

    public class MappingProfileGrading : BaseProfile<TGRADING, VMGrading>
    {
        public MappingProfileGrading(Profile profile) : base(profile)
        {
        }

        protected override void ConfigMapperToEntity()
        {
            _profile.CreateMap<VMGrading, TGRADING>()
                .ForMember(dest => dest.TGRADINGITEMS, opts => opts.MapFrom(src => src.TGRADINGITEMS));
        }

        protected override void ConfigMapperToViewModel()
        {
            _profile.CreateMap<TGRADING, VMGrading>()
               .ForMember(dest => dest.TGRADINGITEMS, opts => opts.MapFrom(src => src.TGRADINGITEMS));
        }
    }

    public class MappingProfileGradingItem : BaseProfile<TGRADINGITEM, VMGradingItem>
    {
        public MappingProfileGradingItem(Profile profile) : base(profile)
        {
        }
    }
}
