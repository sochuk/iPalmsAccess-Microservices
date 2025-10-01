using iPalmsAccess.Entity.Context;
using iPalmsAccess.Shared.Utilities;
using iPalmsAccess.Shared.ViewModel;
using Microsoft.Extensions.Logging;

namespace iPalmsAccess.Shared.Services
{
    public class UnitStructureService //: IUnitStructureService
    {
        protected Dictionary<String, VMUnitStructure> _unitStructures;

        protected readonly PMSContextHO _pmsContextHO;
        protected readonly ILogger<UnitStructureService> _logger;
        public UnitStructureService(PMSContextHO pmsContextHO, ILogger<UnitStructureService> logger)
        {
            _pmsContextHO = pmsContextHO;
            _logger = logger;
            BuildUnitStructures();

        }
        public async Task<VMUnitStructure> GetUnitStructure(string Id)
        {
            try { return _unitStructures[Id]; }
            catch { return null; }
        }

        public void BuildUnitStructures()
        {
            try
            {
                _unitStructures = new Dictionary<string, VMUnitStructure>();
                var root = new VMUnitStructure { Id = "EHP", Name = "Eagle High Plantantions", Type = UnitStructureType.EHP, Level = UnitStructureLevel.EHP };
                var regions = _pmsContextHO.DimUnit.Where(d => d.Active.HasValue && d.Active.Value).GroupBy(d => d.RegionId).Select(d => new { Id = d.Key, Name = d.Max(s => s.RegionName) }).Distinct().ToList();
                var areas = _pmsContextHO.DimUnit.Where(d => d.Active.HasValue && d.Active.Value).GroupBy(d => new { d.RegionId, d.AreaId }).Select(d => new { Region = d.Key.RegionId, Id = d.Key.AreaId, Name = d.Max(s => s.AreaName) }).Distinct().ToList();
                var units = _pmsContextHO.DimUnit.Where(d => d.Active.HasValue && d.Active.Value).GroupBy(d => new { d.AreaId, d.UnitId }).Select(d => new { Area = d.Key.AreaId, Id = d.Key.UnitId }).ToList();
                var vUnits = _pmsContextHO.VUNIT.Where(d => d.ACTIVE.HasValue && d.ACTIVE.Value).ToList();

                var divisions = _pmsContextHO.VDIVISI.Where(d => d.ACTIVE.HasValue && d.ACTIVE.Value).ToList();

                regions.ForEach(r =>
                {
                    var region = new VMUnitStructure
                    {
                        Id = r.Id,
                        //Parent = root, 
                        Level = UnitStructureLevel.Region,
                        Name = r.Name,
                        Type = UnitStructureType.Region
                    };
                    areas.Where(a => a.Region == r.Id).ToList().ForEach(a =>
                    {
                        var area = new VMUnitStructure
                        {
                            Id = a.Id,
                            //Parent = region, 
                            Level = UnitStructureLevel.Area,
                            Name = a.Name,
                            Type = UnitStructureType.Area
                        };
                        units.Where(u => u.Area == a.Id).ToList().ForEach(u =>
                        {
                            var vUnit = vUnits.FirstOrDefault(u1 => u1.ID == u.Id);
                            if (vUnit != null)
                            {
                                UnitStructureType unitType = UnitStructureType.Estate;
                                switch (vUnit.TYPE.ToUpper())
                                {
                                    case "EST":
                                        unitType = UnitStructureType.Estate;
                                        break;

                                    case "MILL":
                                        unitType = UnitStructureType.Mill;
                                        break;

                                    case "BULK":
                                        unitType = UnitStructureType.Bulking;
                                        break;
                                    case "RO":
                                        unitType = UnitStructureType.RO;
                                        break;
                                    case "HO":
                                        unitType = UnitStructureType.HO;
                                        break;

                                }
                                var unit = new VMUnitStructure
                                {
                                    Id = u.Id,
                                    //Parent = area, 
                                    Level = UnitStructureLevel.Unit,
                                    Name = vUnit.NAME,
                                    Type = unitType,
                                    UnitIds = new List<string> { u.Id }
                                };

                                divisions.Where(d => d.UNITCODE == unit.Id).ToList().ForEach(d =>
                                {
                                    var divisi = new VMUnitStructure
                                    {
                                        Id = d.DIVID,
                                        //Parent = unit, 
                                        Level = UnitStructureLevel.Division,
                                        Name = d.FULLNAME,
                                        Type = UnitStructureType.Division,
                                        DivIds = new List<string> { d.DIVID },
                                        UnitIds = new List<string> { d.UNITCODE }
                                    };
                                    unit.DivIds.Add(divisi.Id);
                                    unit.Children.Add(divisi);
                                    try
                                    {
                                        _unitStructures.Add(divisi.Id, divisi);
                                    }
                                    catch { }
                                });
                                try
                                {
                                    _unitStructures.Add(unit.Id, unit);
                                }
                                catch { }
                                area.Children.Add(unit);
                                area.DivIds.AddRange(unit.DivIds);
                                area.UnitIds.Add(unit.Id);
                            }
                        });
                        try
                        {
                            _unitStructures.Add(area.Id, area);
                        }
                        catch { }
                        region.Children.Add(area);
                        region.UnitIds.AddRange(area.UnitIds);
                        region.DivIds.AddRange(area.DivIds);
                    });
                    try
                    {
                        _unitStructures.Add(region.Id, region);
                    }
                    catch { }
                    root.Children.Add(region);
                    root.UnitIds.AddRange(region.UnitIds);
                    root.DivIds.AddRange(region.DivIds);
                });
                try
                {
                    _unitStructures.Add(root.Id, root);
                }
                catch(Exception ex) {
                    _logger.LogError(ex, "Error _unitStructures");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building unit structures");
            }
        }

        public async Task<List<VMUnitStructure>> GetAllUnitStructures()
        {
            return _unitStructures.Values.ToList();
        }

        public async Task<List<VMUnitStructure>> GetUnitStructures(List<string> locationIds)
        {
            if (StandardUtility.IsEmptyList(locationIds)) return new List<VMUnitStructure>();
            return _unitStructures.Values.Where(d => locationIds.Contains(d.Id)).ToList();
        }
    }
}
