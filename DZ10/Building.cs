using System;


namespace TumakovLab1
{
    public class Building
    {
        public int BuildingNumber { get; }
        public int Height { get; set; }
        public int Floors { get; set; }
        public int Apartments { get; set; }
        public int Entrances { get; set; }

        internal Building(int buildingNumber, int height, int floors,
                          int apartments, int entrances)
        {
            BuildingNumber = buildingNumber;
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        internal Building(int buildingNumber, int height, int floors)
            : this(buildingNumber, height, floors, 0, 0)
        {
        }

        internal Building(int buildingNumber, int floors)
            : this(buildingNumber, 0, floors, 0, 0)
        {
        }

        internal Building(int buildingNumber)
            : this(buildingNumber, 0, 0, 0, 0)
        {
        }

        public override string ToString()
        {
            return $"Здание {BuildingNumber}: высота {Height} м, этажей {Floors}, квартир {Apartments}, подъездов {Entrances}";
        }
     
    }
}