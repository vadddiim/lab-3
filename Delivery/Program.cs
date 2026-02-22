namespace Delivery;

public static class Program
{
    public static void Main()
    {
        OrderFactory factory = new DefaultOrderFactory();
        FoodOrder order = factory.Create();

        var builder = new OrderBuilder();
        order = builder
            .AddFood(new FoodItem("Кола", 5.58m))
            .AddFood(new FoodItem("Чипсы", 12.99m))
            .AddFood(new FoodItem("Вода", 1.00m))
            .Build();
        Console.WriteLine("Итого: " + order.TotalCost + " ₽");

        IPay discount = new PercentPayment(10);
        decimal finalPrice = PriceServ.Instance.Calculate(order, discount);
        Console.WriteLine("Итого со скидкой: " + finalPrice + " ₽");

        Console.WriteLine(order.GetStatus());
        order.NextStage();
        Console.WriteLine(order.GetStatus());
        order.NextStage();
        Console.WriteLine(order.GetStatus());
    }
}
