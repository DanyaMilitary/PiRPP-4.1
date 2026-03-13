namespace PP_5._3
{
    public class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car() {}

        public string GetInfoString()
        {
            return $"{brand} {model} ({year})";
        }
    }
}