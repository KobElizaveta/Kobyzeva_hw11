namespace Tumakov_hw11.Build.Class
{
    public class ResidentialComplex
    {
        private Building[] _buildings;
        private int _currentIndex;
        public ResidentialComplex()
        {
            _buildings = new Building[10];
            _currentIndex = 0;
        }
        public ResidentialComplex(int maxCountBuild)
        {
            _buildings = new Building[maxCountBuild];
            _currentIndex = 0;
        }

        public Building this[int index]
        {
            get
            {
                if (index >= 0 || index < _buildings.Length) { return _buildings[index]; }
                else { throw new IndexOutOfRangeException("Здания с таким номером не существует"); }
            }
            set
            {
                if (index >= 0 || index < _buildings.Length) { _buildings[index] = value; }
                else { throw new IndexOutOfRangeException("Такого индекса не существует"); }
            }
        }

        public void AddBuildInArray(Building build)
        {
            if (_currentIndex < _buildings.Length)
            {
                _buildings[_currentIndex] = build;
                _currentIndex++;
            }
            else { Console.WriteLine("Массив зданий заполнен"); }
        }
    }
}
