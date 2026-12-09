using System.Collections;

namespace Tumakov_hw11.Build.Class
{
    public class Creator
    {
        private static float _highDefault = (float)5.0;
        private static byte _floorsDefault = (byte)1;
        private static int _apartamentsDefault = (int)1;
        private static byte _entrancesDefault = (int)1;
        private static Hashtable _buildings = new Hashtable();

        public static Guid CreateBuild(float high, byte floors, int apartaments, byte entrances)
        {
            Guid id = Guid.NewGuid();
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Guid CreateBuild(float high, byte floors, int apartaments)
        {
            Guid id = Guid.NewGuid();
            byte entrances = _entrancesDefault;
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }
        public static Guid CreateBuild(float high, byte floors, byte entrances)
        {
            Guid id = Guid.NewGuid();
            int apartaments = _apartamentsDefault;
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }
        public static Guid CreateBuild(float high, int apartaments, byte entrances)
        {
            Guid id = Guid.NewGuid();
            byte floors = _floorsDefault;
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Guid CreateBuild(byte floors, int apartaments, byte entrances)
        {
            Guid id = Guid.NewGuid();
            float high = _highDefault;
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Guid CreateBuild()
        {
            Guid id = Guid.NewGuid();
            float high = _highDefault;
            byte floors = _floorsDefault;
            int apartaments = _apartamentsDefault;
            byte entrances = _entrancesDefault;
            var building = new Building(id, high, floors, apartaments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Building GetBuilding(Guid id)
        {
            if (_buildings.ContainsKey(id))
            {
                return (Building)_buildings[id];
            }
            else
            {
                return null;
            }
        }

        public static void ReadHashtable()
        {
            if (_buildings.Count == 0)
            {
                Console.WriteLine();
                return;
            }

            foreach (DictionaryEntry build in _buildings)
            {
                Building building = (Building)build.Value;
                Console.WriteLine($"{building.ToString()}");
            }
        }

        public static bool CloseAccount(Guid idToClose)
        {
            if (_buildings.ContainsKey(idToClose))
            {
                _buildings.Remove(idToClose);
                Console.WriteLine($"Аккаунт {idToClose} закрыт");
                return true;
            }
            else
            {
                Console.WriteLine($"Аккаунт {idToClose} не найден. Выполнить операцию не удалось");
                return false;
            }
        }
    }
}
