using System;
using System.Collections;

namespace TumakovLab1
{
    public class Creator
    {
        private static readonly Hashtable _buildings = new Hashtable();

        private Creator()
        {
        }

        public static int CreateBuild(int height, int floors, int apartments, int entrances)
        {
            int number = GetNextNumber();
            var building = new Building(number, height, floors, apartments, entrances);
            _buildings[number] = building;
            return building.BuildingNumber;
        }

        public static int CreateBuild(int height, int floors)
        {
            int number = GetNextNumber();
            var building = new Building(number, height, floors);
            _buildings[number] = building;
            return building.BuildingNumber;
        }

        public static int CreateBuild(int floors)
        {
            int number = GetNextNumber();
            var building = new Building(number, floors);
            _buildings[number] = building;
            return building.BuildingNumber;
        }

        public static int CreateBuild()
        {
            int number = GetNextNumber();
            var building = new Building(number);
            _buildings[number] = building;
            return building.BuildingNumber;
        }

        private static int GetNextNumber()
        {
            if (_buildings.Count == 0)
            {
                return 1;
            }
            else
            {
                int max = 0;
                foreach (int key in _buildings.Keys)
                {
                    if (key > max)
                    {
                        max = key;
                    }
                }
                return max + 1;
            }
        }

        public static Building GetBuilding(int number)
        {
            if (!_buildings.ContainsKey(number))
            {
                throw new KeyNotFoundException($"Здание №{number} не найдено.");
            }
            else
            {
                return (Building)_buildings[number];
            }
        }

        public static bool RemoveBuilding(int number)
        {
            if (!_buildings.ContainsKey(number))
            {
                return false;
            }
            else
            {
                _buildings.Remove(number);
                return true;
            }
        }

        public static int Count
        {
            get
            {
                return _buildings.Count;
            }
        }
    }
}