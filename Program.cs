Console.WriteLine("ПИЦЦЕРИЯ");
while(true){
    Console.Write("как вас зовут? ");
    string name = Console.ReadLine();
    Console.WriteLine("Выберите пиццу:");
    Console.WriteLine("1. Маргарита (500 руб)");
    Console.WriteLine("2. Пепперони (700 руб)");
    Console.WriteLine("3. 4 сыра (850 руб)");
    Console.Write("Ваш выбор (1, 2, или 3): ");
    string choice = Console.ReadLine();
    string pizza = "";
    int price = 0;

    switch(choice){
        case "1":
            pizza = "Маргарита";
            price = 500;
            break;
        case "2":
            pizza = "Пепперони";
            price = 700;
            break;
        case "3":
            pizza = "4 сыра";
            price = 850;
            break;
        default:
            Console.WriteLine("такой пиццы нет. Попробуйте снова.");
            continue;
    }
    Console.WriteLine($"Вы выбрали: {pizza} за {price} руб.");
    Console.Write("Оформляем заказ? (Да / Нет): ");
    string answer = Console.ReadLine();
    if (answer == "Да"){
        Console.WriteLine("ВАШ ЗАКАЗ");
        Console.WriteLine($"Клиент: {name}");
        Console.WriteLine($"Пицца: {pizza}");
        Console.WriteLine($"К оплате: {price} руб.");
        Console.WriteLine("Приятного аппетита!");
        break;
    }
    else if (answer == "Нет"){
        Console.WriteLine("Заказ отменен");
        break;
    }    
}
