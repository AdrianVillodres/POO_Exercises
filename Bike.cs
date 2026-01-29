namespace POOExercises
{
    public class Bike
    {
        private int wheels;
        private string brand;
        private string color;
        private double price;

        public int GetWheels() { return this.wheels; }
        public string GetBrand() { return this.brand; }
        public string GetColor() { return this.color;  }
        public double GetPrice() { return this.price; }

        public void SetWheels(int wheels) { this.wheels = wheels; }
        public void SetBrand(string brand) { this.brand = brand; }
        public void SetColor(string color) { this.color = color; }
        public void SetPrice(double price) { this.price = price; }

        public Bike(int wheels, string brand, string color, double price)
        {
            this.SetWheels(wheels);
            this.SetBrand(brand);
            this.SetColor(color);
            this.SetPrice(price);
        }
    }
}
