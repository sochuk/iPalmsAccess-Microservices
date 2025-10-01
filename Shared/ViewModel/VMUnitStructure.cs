using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.ViewModel
{
    public class VMUnitStructure
    {
        public VMUnitStructure() { }

        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public UnitStructureType Type { get; set; } =UnitStructureType.EHP;
        public UnitStructureLevel Level { get; set; }
        public List<VMUnitStructure> Children { get; set; } =  new List<VMUnitStructure>();

        public bool IsLowest => !Children.Any();
        public VMUnitStructure Parent { get; set; }
        public bool IsHighest => Parent == null;

        public List<string> UnitIds { get; set; } = new List<string>();
        public List<string> DivIds { get; set; } = new List<string>();
    }


}

public enum UnitStructureLevel
{
    EHP,
    Region,
    Area,
    Unit,
    Division
}

public enum UnitStructureType
{
    EHP,
    Region,
    Area,
    Estate,
    Mill,
    Bulking,
    RO,
    HO,
    Division
}
