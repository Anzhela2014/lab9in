public class Product {
    public string Name; //название
    public double Price; //цена
    public string Category; //категория
    public int Stock { get; private set; } //это могумт меня только методы самого product //это количество
    public bool IsAvailable; //в продаже или нет

    public Product(string name, double price, string category, int stock) {
        Name = name;
        Price = price;
        Category = category;

        if (stock < 0) {
            Stock = 0;
        } else {
            Stock = stock;
        }

        IsAvailable = true;
    }

    public void AddStock(int amount) { //сколько штук привезли на склад
        if (amount <= 0) {
            return;
        }

        Stock += amount;
    }

    public bool TrySell(int amount) { //возвращаем true ili false
        if (amount <= 0) {
            return false;
        }
        if (!IsAvailable) {
            return false;
        }
        if (Stock < amount) {
            return false;
        }

        Stock -= amount;
        if (Stock == 0) {
            IsAvailable = false;
        }
        return true; //товар продан 
    }

    public string GetInfo() {
        return $"Товар: {Name}, категория: {Category}, цена: {Price} руб., на складе: {Stock}, в наличии: {IsAvailable}";
    }
}
//сам метод ничего не печатает